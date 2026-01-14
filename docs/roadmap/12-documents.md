# Phase 12 — Document Attachments

> **Status:** 🔲 Planned  
> **Priority:** Medium  
> **Module:** `src/Modules/Documents/`

## Overview

Add file attachment support for storing and managing documents related to bookings, clients, and suppliers. This includes supplier contracts, signed vouchers, passport copies, and other supporting documents.

## Why This Matters

- **Contract storage**: Keep supplier contracts accessible for rate verification
- **Traveler documents**: Store passport copies, visa documents for groups
- **Signed vouchers**: Keep proof of service delivery
- **Audit trail**: Documents support financial and operational records

---

## Scope

### 12A — Document Storage Infrastructure

**Goal:** Create a generic document storage system that can attach files to any entity.

#### Data Model

```csharp
// src/Modules/Documents/Entities/Document.cs
public class Document : IAuditableEntity
{
    public int Id { get; set; }
    public string TenantId { get; set; }
    
    // File metadata
    public string FileName { get; set; }          // Original filename
    public string StoredFileName { get; set; }    // UUID-based stored name
    public string ContentType { get; set; }       // MIME type
    public long FileSize { get; set; }            // Bytes
    public string Extension { get; set; }         // .pdf, .jpg, etc.
    
    // Storage
    public StorageLocation Location { get; set; } // Local, R2, S3
    public string StoragePath { get; set; }       // Path within storage
    
    // Polymorphic association
    public string EntityType { get; set; }        // "Booking", "Client", "Supplier"
    public int EntityId { get; set; }
    
    // Categorization
    public DocumentCategory Category { get; set; }
    public string Description { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
}

public enum StorageLocation
{
    Local,       // wwwroot/uploads (development)
    CloudflareR2 // Production
}

public enum DocumentCategory
{
    Contract,
    SignedVoucher,
    Passport,
    Visa,
    Insurance,
    Invoice,
    Receipt,
    Other
}
```

#### Storage Service

```csharp
// src/Modules/Documents/Services/IDocumentStorageService.cs
public interface IDocumentStorageService
{
    Task<Document> UploadAsync(IFormFile file, string entityType, int entityId, 
        DocumentCategory category, string description = null);
    Task<Stream> DownloadAsync(int documentId);
    Task DeleteAsync(int documentId);
    Task<List<Document>> GetForEntityAsync(string entityType, int entityId);
    string GetPublicUrl(Document document); // For temporary access
}

// src/Modules/Documents/Services/DocumentStorageService.cs
public class DocumentStorageService : IDocumentStorageService
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly CloudflareR2Settings _r2Settings;
    private readonly ILogger<DocumentStorageService> _logger;
    
    public async Task<Document> UploadAsync(IFormFile file, string entityType, 
        int entityId, DocumentCategory category, string description = null)
    {
        // Validate file
        ValidateFile(file);
        
        // Generate stored filename
        var extension = Path.GetExtension(file.FileName);
        var storedFileName = $"{Guid.NewGuid()}{extension}";
        
        // Determine storage location based on environment
        var location = _env.IsDevelopment() ? StorageLocation.Local : StorageLocation.CloudflareR2;
        
        // Store file
        var storagePath = await StoreFileAsync(file, storedFileName, location);
        
        // Create document record
        var document = new Document
        {
            FileName = file.FileName,
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            Extension = extension,
            Location = location,
            StoragePath = storagePath,
            EntityType = entityType,
            EntityId = entityId,
            Category = category,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };
        
        _db.Documents.Add(document);
        await _db.SaveChangesAsync();
        
        return document;
    }
    
    private void ValidateFile(IFormFile file)
    {
        // Max 10MB
        if (file.Length > 10 * 1024 * 1024)
            throw new InvalidOperationException("File size exceeds 10MB limit");
        
        // Allowed extensions
        var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            throw new InvalidOperationException($"File type {extension} not allowed");
    }
    
    private async Task<string> StoreFileAsync(IFormFile file, string storedFileName, 
        StorageLocation location)
    {
        if (location == StorageLocation.Local)
        {
            var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);
            
            var filePath = Path.Combine(uploadsPath, storedFileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            
            return $"uploads/{storedFileName}";
        }
        else
        {
            // Use existing R2 client from backup service pattern
            return await UploadToR2Async(file, storedFileName);
        }
    }
}
```

#### Controller

```csharp
// src/Modules/Documents/Controllers/DocumentsController.cs
[Route("[controller]")]
[Authorize]
public class DocumentsController : Controller
{
    private readonly IDocumentStorageService _documentService;
    
    [HttpPost("Upload")]
    public async Task<IActionResult> Upload(
        [FromForm] IFormFile file,
        [FromForm] string entityType,
        [FromForm] int entityId,
        [FromForm] DocumentCategory category,
        [FromForm] string description)
    {
        try
        {
            var document = await _documentService.UploadAsync(
                file, entityType, entityId, category, description);
            
            return this.SwapView("_DocumentRow", document);
        }
        catch (InvalidOperationException ex)
        {
            return this.SwapResponse()
                .Toast(ex.Message, ToastType.Error)
                .Build();
        }
    }
    
    [HttpGet("{id}/Download")]
    public async Task<IActionResult> Download(int id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null) return NotFound();
        
        var stream = await _documentService.DownloadAsync(id);
        return File(stream, document.ContentType, document.FileName);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _documentService.DeleteAsync(id);
        
        return this.SwapResponse()
            .Remove($"#document-{id}")
            .Toast("Document deleted", ToastType.Success)
            .Build();
    }
    
    [HttpGet("For/{entityType}/{entityId}")]
    public async Task<IActionResult> ListForEntity(string entityType, int entityId)
    {
        var documents = await _documentService.GetForEntityAsync(entityType, entityId);
        return this.SwapView("_DocumentList", documents);
    }
}
```

---

### 12B — Booking Documents

**Goal:** Attach documents to bookings (signed vouchers, receipts, etc.).

#### UI Component

Create a reusable document attachment component:

```html
<!-- Views/Shared/_DocumentAttachments.cshtml -->
@model DocumentAttachmentsViewModel

<div class="documents-section" id="documents-@Model.EntityType-@Model.EntityId">
    <div class="section-header">
        <h4>📎 Documents</h4>
        <button type="button" class="btn btn-sm btn-secondary"
                onclick="document.getElementById('doc-upload-@Model.EntityId').click()">
            ➕ Add Document
        </button>
    </div>
    
    <input type="file" id="doc-upload-@Model.EntityId" class="hidden"
           hx-post="/Documents/Upload"
           hx-encoding="multipart/form-data"
           hx-target="#document-list-@Model.EntityId"
           hx-swap="beforeend"
           hx-vals='{"entityType": "@Model.EntityType", "entityId": "@Model.EntityId", "category": "Other"}' />
    
    <div id="document-list-@Model.EntityId" class="document-list">
        @foreach (var doc in Model.Documents)
        {
            <partial name="_DocumentRow" model="doc" />
        }
        
        @if (!Model.Documents.Any())
        {
            <div class="empty-state small">
                <p>No documents attached yet.</p>
            </div>
        }
    </div>
</div>
```

```html
<!-- Views/Shared/_DocumentRow.cshtml -->
@model Document

<div class="document-row" id="document-@Model.Id">
    <div class="document-icon">
        @(Model.Extension switch
        {
            ".pdf" => "📄",
            ".jpg" or ".jpeg" or ".png" => "🖼️",
            ".doc" or ".docx" => "📝",
            _ => "📎"
        })
    </div>
    <div class="document-info">
        <span class="document-name">@Model.FileName</span>
        <span class="document-meta">
            @Model.Category • @(Model.FileSize / 1024)KB • @Model.CreatedAt.ToString("d MMM yyyy")
        </span>
    </div>
    <div class="document-actions">
        <a href="/Documents/@Model.Id/Download" class="btn btn-icon" title="Download">
            ⬇️
        </a>
        <button type="button" class="btn btn-icon btn-danger"
                hx-delete="/Documents/@Model.Id"
                hx-confirm="Delete this document?"
                title="Delete">
            🗑️
        </button>
    </div>
</div>
```

#### Booking Detail Integration

Add documents section to booking detail page:

```html
<!-- Bookings/Details.cshtml -->
<!-- After booking items section -->
<div class="card">
    <partial name="_DocumentAttachments" model="new DocumentAttachmentsViewModel 
    { 
        EntityType = \"Booking\", 
        EntityId = Model.Id, 
        Documents = Model.Documents 
    }" />
</div>
```

---

### 12C — Client Documents

**Goal:** Store client-related documents (contracts, agreements).

#### Client Detail Integration

```html
<!-- Clients/Details.cshtml -->
<div class="card">
    <partial name="_DocumentAttachments" model="new DocumentAttachmentsViewModel 
    { 
        EntityType = \"Client\", 
        EntityId = Model.Id, 
        Documents = Model.Documents 
    }" />
</div>
```

---

### 12D — Supplier Documents (Inventory)

**Goal:** Attach contracts and rate sheets to suppliers.

#### Supplier Card

Add documents tab to supplier/inventory item detail:

```html
<!-- Inventory/_SupplierDocuments.cshtml -->
<div class="tab-content" id="supplier-documents-@Model.Id">
    <partial name="_DocumentAttachments" model="new DocumentAttachmentsViewModel 
    { 
        EntityType = \"Supplier\", 
        EntityId = Model.Id, 
        Documents = Model.Documents,
        AllowedCategories = new[] { DocumentCategory.Contract, DocumentCategory.Invoice }
    }" />
</div>
```

---

### 12E — Signed Vouchers

**Goal:** Upload signed voucher photos from the field.

#### Mobile-Friendly Upload

For voucher uploads, support camera capture on mobile:

```html
<!-- Bookings/_VoucherUpload.cshtml -->
<div class="voucher-upload-section">
    <h4>📷 Signed Voucher</h4>
    
    @if (Model.HasSignedVoucher)
    {
        <div class="signed-voucher-preview">
            <img src="/Documents/@Model.SignedVoucherId/Preview" alt="Signed voucher" />
            <a href="/Documents/@Model.SignedVoucherId/Download" class="btn btn-sm">
                ⬇️ Download Original
            </a>
        </div>
    }
    else
    {
        <div class="voucher-upload-options">
            <!-- Camera capture on mobile -->
            <input type="file" id="voucher-camera-@Model.Id" 
                   accept="image/*" capture="environment"
                   hx-post="/Bookings/@Model.Id/UploadSignedVoucher"
                   hx-encoding="multipart/form-data"
                   hx-target="#voucher-section-@Model.Id"
                   class="hidden" />
            
            <button type="button" class="btn btn-primary"
                    onclick="document.getElementById('voucher-camera-@Model.Id').click()">
                📷 Take Photo
            </button>
            
            <!-- File upload fallback -->
            <input type="file" id="voucher-file-@Model.Id" 
                   accept="image/*,.pdf"
                   hx-post="/Bookings/@Model.Id/UploadSignedVoucher"
                   hx-encoding="multipart/form-data"
                   hx-target="#voucher-section-@Model.Id"
                   class="hidden" />
            
            <button type="button" class="btn btn-secondary"
                    onclick="document.getElementById('voucher-file-@Model.Id').click()">
                📁 Upload File
            </button>
        </div>
    }
</div>
```

---

## Storage Configuration

### Local Development

```json
// appsettings.Development.json
{
  "Documents": {
    "StorageType": "Local",
    "LocalPath": "wwwroot/uploads",
    "MaxFileSizeMB": 10
  }
}
```

### Production (Cloudflare R2)

```json
// appsettings.Production.json
{
  "Documents": {
    "StorageType": "CloudflareR2",
    "MaxFileSizeMB": 10
  },
  "CloudflareR2Settings": {
    "AccessKey": "...",
    "SecretKey": "...",
    "BucketName": "agency-documents",
    "Endpoint": "https://xxx.r2.cloudflarestorage.com",
    "DocumentPrefix": "documents/"
  }
}
```

---

## Security Considerations

1. **File validation**: Check MIME type matches extension, scan for malicious content
2. **Access control**: Documents inherit permissions from parent entity
3. **Signed URLs**: For R2, generate time-limited signed URLs for downloads
4. **Size limits**: Enforce 10MB per file, consider total storage quotas per tenant

```csharp
// Validate file content matches claimed type
private bool ValidateFileContent(IFormFile file)
{
    using var reader = new BinaryReader(file.OpenReadStream());
    var bytes = reader.ReadBytes(8);
    
    // Check magic bytes
    return file.ContentType switch
    {
        "application/pdf" => bytes.Take(4).SequenceEqual(new byte[] { 0x25, 0x50, 0x44, 0x46 }),
        "image/jpeg" => bytes.Take(2).SequenceEqual(new byte[] { 0xFF, 0xD8 }),
        "image/png" => bytes.Take(8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
        _ => true // Allow other types without magic byte check
    };
}
```

---

## Acceptance Criteria

- [ ] Upload documents to bookings, clients, and suppliers
- [ ] Download documents with original filename
- [ ] Delete documents with cascade cleanup from storage
- [ ] View document list per entity
- [ ] Mobile camera capture for signed vouchers
- [ ] File type and size validation
- [ ] Local storage for development
- [ ] Cloudflare R2 for production
- [ ] Documents included in audit trail

---

## Test Coverage

Add `DocumentStorageServiceTests.cs`:

```csharp
public class DocumentStorageServiceTests
{
    [Fact] public async Task Upload_ValidFile_CreatesDocumentRecord() { }
    [Fact] public async Task Upload_OversizedFile_ThrowsException() { }
    [Fact] public async Task Upload_InvalidExtension_ThrowsException() { }
    [Fact] public async Task Download_ExistingDocument_ReturnsStream() { }
    [Fact] public async Task Delete_RemovesFileAndRecord() { }
    [Fact] public async Task GetForEntity_ReturnsFilteredDocuments() { }
}
```

---

## Files to Create/Modify

| Action | File |
|--------|------|
| Create | `src/Modules/Documents/Entities/Document.cs` |
| Create | `src/Modules/Documents/Services/IDocumentStorageService.cs` |
| Create | `src/Modules/Documents/Services/DocumentStorageService.cs` |
| Create | `src/Modules/Documents/Controllers/DocumentsController.cs` |
| Create | `src/Modules/Documents/Views/Shared/_DocumentAttachments.cshtml` |
| Create | `src/Modules/Documents/Views/Shared/_DocumentRow.cshtml` |
| Modify | `src/Modules/Bookings/Views/Bookings/Details.cshtml` |
| Modify | `src/Modules/Clients/Views/Clients/Details.cshtml` |
| Create | `src/Data/Migrations/XXXXXX_AddDocuments.cs` |
| Create | `tests/DocumentStorageServiceTests.cs` |

---

*Phase 12 provides secure document management for operational records.*
