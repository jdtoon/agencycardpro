using AgencyCardPro.Data;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Clients.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Tests;

public class ClientContactServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ClientContactService _sut;

    public ClientContactServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new ClientContactService(_db);
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    [Fact]
    public async Task CreateAsync_CreatesContact_WithAllFields()
    {
        // Arrange
        var client = new Client { Name = "Test Client", ClientType = ClientType.Company };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var dto = new ClientContactFormDto
        {
            ClientId = client.Id,
            Name = "Jane Smith",
            Title = "Manager",
            Email = "jane@example.com",
            Phone = "+1234567890",
            IsPrimary = true,
            ReceivesQuotes = true,
            ReceivesInvoices = true,
            ReceivesBookingConfirmations = false,
            Notes = "Main contact"
        };

        // Act
        var contact = await _sut.CreateAsync(dto);

        // Assert
        Assert.NotNull(contact);
        Assert.Equal("Jane Smith", contact.Name);
        Assert.Equal("Manager", contact.Title);
        Assert.Equal("jane@example.com", contact.Email);
        Assert.Equal("+1234567890", contact.Phone);
        Assert.True(contact.IsPrimary);
        Assert.True(contact.ReceivesQuotes);
        Assert.True(contact.ReceivesInvoices);
        Assert.False(contact.ReceivesBookingConfirmations);
        Assert.Equal("Main contact", contact.Notes);
        Assert.Equal(client.Id, contact.ClientId);
    }

    [Fact]
    public async Task CreateAsync_EnforcesSinglePrimaryContact_UnmarksExisting()
    {
        // Arrange
        var client = new Client { Name = "Test Client", ClientType = ClientType.Company };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        // Create first primary contact
        var firstContact = new ClientContact
        {
            ClientId = client.Id,
            Name = "First Contact",
            IsPrimary = true
        };
        _db.ClientContacts.Add(firstContact);
        await _db.SaveChangesAsync();

        // Act - Create second primary contact
        var dto = new ClientContactFormDto
        {
            ClientId = client.Id,
            Name = "Second Contact",
            IsPrimary = true
        };
        var secondContact = await _sut.CreateAsync(dto);

        // Assert
        await _db.Entry(firstContact).ReloadAsync();
        Assert.False(firstContact.IsPrimary, "First contact should no longer be primary");
        Assert.True(secondContact.IsPrimary, "Second contact should be primary");
    }

    [Fact]
    public async Task UpdateAsync_ChangesContactFields()
    {
        // Arrange
        var client = new Client { Name = "Test Client", ClientType = ClientType.Company };
        var contact = new ClientContact
        {
            ClientId = client.Id,
            Name = "Original Name",
            Email = "original@example.com",
            IsPrimary = false
        };
        _db.Clients.Add(client);
        _db.ClientContacts.Add(contact);
        await _db.SaveChangesAsync();

        var dto = new ClientContactFormDto
        {
            ClientId = client.Id,
            Name = "Updated Name",
            Title = "Director",
            Email = "updated@example.com",
            Phone = "+9876543210",
            IsPrimary = false,
            ReceivesQuotes = false,
            ReceivesInvoices = true,
            ReceivesBookingConfirmations = false,
            Notes = "Updated notes"
        };

        // Act
        var updated = await _sut.UpdateAsync(contact.Id, dto);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Updated Name", updated.Name);
        Assert.Equal("Director", updated.Title);
        Assert.Equal("updated@example.com", updated.Email);
        Assert.Equal("+9876543210", updated.Phone);
        Assert.False(updated.IsPrimary);
        Assert.False(updated.ReceivesQuotes);
        Assert.True(updated.ReceivesInvoices);
        Assert.Equal("Updated notes", updated.Notes);
    }

    [Fact]
    public async Task UpdateAsync_ToIsPrimaryTrue_UnmarksOtherPrimary()
    {
        // Arrange
        var client = new Client { Name = "Test Client", ClientType = ClientType.Company };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var primaryContact = new ClientContact
        {
            ClientId = client.Id,
            Name = "Primary Contact",
            IsPrimary = true
        };
        var secondaryContact = new ClientContact
        {
            ClientId = client.Id,
            Name = "Secondary Contact",
            IsPrimary = false
        };
        _db.ClientContacts.Add(primaryContact);
        _db.ClientContacts.Add(secondaryContact);
        await _db.SaveChangesAsync();

        // Act - Update secondary to primary
        var dto = new ClientContactFormDto
        {
            ClientId = client.Id,
            Name = "Secondary Contact",
            IsPrimary = true
        };
        await _sut.UpdateAsync(secondaryContact.Id, dto);

        // Assert
        await _db.Entry(primaryContact).ReloadAsync();
        await _db.Entry(secondaryContact).ReloadAsync();
        Assert.False(primaryContact.IsPrimary, "Original primary should be unmarked");
        Assert.True(secondaryContact.IsPrimary, "Updated contact should be primary");
    }

    [Fact]
    public async Task DeleteAsync_RemovesContact()
    {
        // Arrange
        var client = new Client { Name = "Test Client", ClientType = ClientType.Company };
        var contact = new ClientContact
        {
            ClientId = client.Id,
            Name = "To Be Deleted"
        };
        _db.Clients.Add(client);
        _db.ClientContacts.Add(contact);
        await _db.SaveChangesAsync();

        // Act
        await _sut.DeleteAsync(contact.Id);

        // Assert
        var exists = await _db.ClientContacts.AnyAsync(c => c.Id == contact.Id);
        Assert.False(exists, "Contact should be deleted");
    }

    [Fact]
    public async Task GetForClientAsync_ReturnsContactsOrderedByIsPrimaryThenName()
    {
        // Arrange
        var client = new Client { Name = "Test Client", ClientType = ClientType.Company };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var contacts = new[]
        {
            new ClientContact { ClientId = client.Id, Name = "Charlie", IsPrimary = false },
            new ClientContact { ClientId = client.Id, Name = "Alice", IsPrimary = true },
            new ClientContact { ClientId = client.Id, Name = "Bob", IsPrimary = false }
        };
        _db.ClientContacts.AddRange(contacts);
        await _db.SaveChangesAsync();

        // Act
        var result = await _sut.GetForClientAsync(client.Id);

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("Alice", result[0].Name); // Primary first
        Assert.True(result[0].IsPrimary);
        Assert.Equal("Bob", result[1].Name);   // Then alphabetical
        Assert.False(result[1].IsPrimary);
        Assert.Equal("Charlie", result[2].Name);
        Assert.False(result[2].IsPrimary);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsContact_WhenExists()
    {
        // Arrange
        var client = new Client { Name = "Test Client", ClientType = ClientType.Company };
        var contact = new ClientContact
        {
            ClientId = client.Id,
            Name = "Test Contact",
            Email = "test@example.com"
        };
        _db.Clients.Add(client);
        _db.ClientContacts.Add(contact);
        await _db.SaveChangesAsync();

        // Act
        var result = await _sut.GetByIdAsync(contact.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Contact", result.Name);
        Assert.Equal("test@example.com", result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        // Act
        var result = await _sut.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }
}
