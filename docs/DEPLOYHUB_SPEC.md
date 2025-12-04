# DeployHub - Multi-Tenant Deployment Management Platform

> **Purpose:** Centralized management platform for deploying and managing multiple instances of your software products (AgencyCardPro, ClinicDiary, future apps) across Hetzner servers via Coolify.
> **Architecture:** Single-tenant deployments, multi-app management
> **Target:** LLM-ready specification for implementation

---

## Key Resources

| Resource | URL |
|----------|-----|
| **Swap.Htmx Template** | https://github.com/jdtoon/swap/tree/develop/templates (use `swap-modular`) |
| **Swap.Htmx Docs** | See `docs/swap.htmx.llms.txt` and `docs/htmx.llms.txt` |
| **Peach Payments Docs** | https://developer.peachpayments.com/docs |
| **Peach Payments API** | https://developer.peachpayments.com/reference |
| **Peach Recurring** | https://developer.peachpayments.com/docs/dashboard-recurring |
| **Coolify API** | https://coolify.io/docs/api-reference |
| **Cloudflare API** | https://developers.cloudflare.com/api |

---

## Executive Summary

### The Problem

You have multiple software products (AgencyCardPro, ClinicDiary) deployed as isolated, single-tenant Docker containers. Each client gets:
- Their own container
- Their own SQLite database
- Their own subdomain
- Automated R2 backups

Currently managed manually via Coolify UI. As client count grows, you need:
- Centralized deployment management
- Automated provisioning
- Recurring payment tracking
- Health monitoring
- Configuration management

### The Solution

**DeployHub** - A self-hosted PaaS management layer that:
1. Deploys new client instances automatically
2. Manages Coolify via API
3. Tracks subscriptions and payments
4. Monitors all instances
5. Handles multi-app, multi-server deployments

---

## System Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                         DEPLOYHUB                                    │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌────────────┐ │
│  │  Dashboard  │  │  Tenant     │  │  Billing    │  │  Monitoring│ │
│  │  UI         │  │  Manager    │  │  Manager    │  │  Service   │ │
│  └─────────────┘  └─────────────┘  └─────────────┘  └────────────┘ │
│         │                │                │               │         │
│  ┌──────┴────────────────┴────────────────┴───────────────┴──────┐ │
│  │                      Core Services                             │ │
│  │  • Coolify API Client     • GitHub Integration                │ │
│  │  • Cloudflare DNS Client  • Stripe/Payment Integration        │ │
│  │  • Health Check Poller    • Notification Service              │ │
│  └───────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────┘
                    │              │              │
                    ▼              ▼              ▼
            ┌───────────┐  ┌───────────┐  ┌───────────┐
            │ Hetzner   │  │ Hetzner   │  │ Hetzner   │
            │ Server 1  │  │ Server 2  │  │ Server 3  │
            │ (Coolify) │  │ (Coolify) │  │ (Coolify) │
            └─────┬─────┘  └─────┬─────┘  └─────┬─────┘
                  │              │              │
         ┌────────┼────────┐    │    ┌─────────┼────────┐
         ▼        ▼        ▼    ▼    ▼         ▼        ▼
    ┌────────┐┌────────┐┌────────┐┌────────┐┌────────┐┌────────┐
    │Client A││Client B││Client C││Client D││Client E││Client F│
    │Agency  ││Agency  ││Clinic  ││Clinic  ││Agency  ││Clinic  │
    │CardPro ││CardPro ││Diary   ││Diary   ││CardPro ││Diary   │
    └────────┘└────────┘└────────┘└────────┘└────────┘└────────┘
```

---

## Data Model

### Core Entities

```
┌─────────────────────────────────────────────────────────────────┐
│ Product                                                          │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ Name: string (e.g., "AgencyCardPro", "ClinicDiary")             │
│ Slug: string (e.g., "agencycardpro", "clinicdiary")             │
│ GitHubRepo: string (e.g., "jdtoon/agencycardpro")               │
│ DefaultBranch: string (e.g., "master")                          │
│ DockerContext: string (e.g., "src")                             │
│ DockerfilePath: string (e.g., "src/Dockerfile")                 │
│ HealthEndpoint: string (e.g., "/health")                        │
│ BackupHealthEndpoint: string (e.g., "/Settings/Backup/Health")  │
│ DefaultEnvTemplate: json (default environment variables)         │
│ ResourcePresets: json (memory/cpu presets per tier)             │
│ IsActive: bool                                                   │
│ CreatedAt: datetime                                              │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Server                                                           │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ Name: string (e.g., "hetzner-prod-01")                          │
│ Provider: string (e.g., "Hetzner")                              │
│ IpAddress: string                                                │
│ CoolifyUrl: string (e.g., "https://coolify.server1.example.com")│
│ CoolifyApiToken: string (encrypted)                             │
│ SshKeyId: int (FK)                                              │
│ Region: string (e.g., "fsn1", "nbg1")                           │
│ Specs: json (vCPU, RAM, Disk)                                   │
│ MaxMemoryMb: int                                                 │
│ AllocatedMemoryMb: int (computed from tenants)                  │
│ Status: enum (Online, Offline, Maintenance)                      │
│ LastHealthCheck: datetime                                        │
│ CreatedAt: datetime                                              │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Tenant                                                           │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ ProductId: int (FK → Product)                                    │
│ ServerId: int (FK → Server)                                      │
│ Name: string (client/company name)                               │
│ Slug: string (url-safe identifier)                              │
│ Subdomain: string (e.g., "acme" → acme.agencycardpro.com)       │
│ CustomDomain: string? (optional custom domain)                   │
│ CoolifyProjectId: string (Coolify's internal ID)                │
│ CoolifyApplicationId: string                                     │
│ Status: enum (Provisioning, Active, Suspended, Terminated)       │
│ Tier: enum (Starter, Professional, Enterprise)                   │
│ EnvironmentVariables: json (encrypted)                          │
│ ResourceLimits: json (memory, cpu overrides)                    │
│ AdminEmail: string                                               │
│ AdminName: string                                                │
│ ContactEmail: string                                             │
│ ContactPhone: string?                                            │
│ Notes: string?                                                   │
│ ProvisionedAt: datetime?                                         │
│ LastDeployedAt: datetime?                                        │
│ LastHealthyAt: datetime?                                         │
│ CreatedAt: datetime                                              │
│ CreatedByUserId: string                                          │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Subscription                                                     │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ TenantId: int (FK → Tenant)                                      │
│ PlanId: int (FK → Plan)                                          │
│ Status: enum (Active, PastDue, Cancelled, Paused)               │
│ CurrentPeriodStart: datetime                                     │
│ CurrentPeriodEnd: datetime                                       │
│ PeachRegistrationId: string? (tokenised card for recurring)      │
│ PeachCustomerId: string?                                         │
│ PaymentMethod: enum (PeachPayments, Manual, Free)               │
│ MonthlyAmount: decimal                                           │
│ Currency: string (ZAR, USD, etc.)                               │
│ TrialEndsAt: datetime?                                           │
│ CancelledAt: datetime?                                           │
│ CreatedAt: datetime                                              │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Plan                                                             │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ ProductId: int (FK → Product)                                    │
│ Name: string (e.g., "Starter", "Professional")                  │
│ Slug: string                                                     │
│ MonthlyPrice: decimal                                            │
│ AnnualPrice: decimal                                             │
│ Currency: string                                                 │
│ MemoryLimitMb: int                                               │
│ CpuLimit: decimal                                                │
│ Features: json (feature flags enabled)                          │
│ IsActive: bool                                                   │
│ SortOrder: int                                                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ HealthCheck                                                      │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ TenantId: int (FK → Tenant)                                      │
│ CheckedAt: datetime                                              │
│ Endpoint: string                                                 │
│ StatusCode: int                                                  │
│ ResponseTimeMs: int                                              │
│ IsHealthy: bool                                                  │
│ ErrorMessage: string?                                            │
│ Details: json?                                                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Deployment                                                       │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ TenantId: int (FK → Tenant)                                      │
│ TriggeredAt: datetime                                            │
│ TriggeredByUserId: string                                        │
│ GitCommit: string                                                │
│ GitBranch: string                                                │
│ Status: enum (Queued, Building, Deploying, Success, Failed)      │
│ CoolifyDeploymentId: string?                                     │
│ StartedAt: datetime?                                             │
│ CompletedAt: datetime?                                           │
│ Logs: text?                                                      │
│ ErrorMessage: string?                                            │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│ Invoice                                                          │
├─────────────────────────────────────────────────────────────────┤
│ Id: int (PK)                                                     │
│ TenantId: int (FK → Tenant)                                      │
│ SubscriptionId: int (FK → Subscription)                          │
│ InvoiceNumber: string                                            │
│ PeriodStart: datetime                                            │
│ PeriodEnd: datetime                                              │
│ Amount: decimal                                                  │
│ Currency: string                                                 │
│ Status: enum (Draft, Sent, Paid, Overdue, Cancelled)            │
│ PeachTransactionId: string?                                      │
│ PeachMerchantTransactionId: string?                             │
│ PaidAt: datetime?                                                │
│ DueAt: datetime                                                  │
│ SentAt: datetime?                                                │
│ PdfUrl: string?                                                  │
│ CreatedAt: datetime                                              │
└─────────────────────────────────────────────────────────────────┘
```

---

## API Integrations

### 1. Coolify API

Coolify exposes a REST API for automation:

```
Base URL: https://coolify.yourserver.com/api/v1
Auth: Bearer token (from Coolify settings)
```

**Key Endpoints:**

| Action | Method | Endpoint |
|--------|--------|----------|
| List projects | GET | `/projects` |
| Create project | POST | `/projects` |
| List applications | GET | `/applications` |
| Create application | POST | `/applications` |
| Deploy application | POST | `/applications/{uuid}/deploy` |
| Get deployment status | GET | `/deployments/{uuid}` |
| Update env variables | PATCH | `/applications/{uuid}/envs` |
| Start/Stop/Restart | POST | `/applications/{uuid}/start\|stop\|restart` |
| Get logs | GET | `/applications/{uuid}/logs` |

**Example: Create Application**

```json
POST /api/v1/applications
{
  "project_uuid": "xxx",
  "server_uuid": "xxx", 
  "environment_name": "production",
  "type": "dockerfile",
  "name": "acme-agencycardpro",
  "fqdn": "acme.agencycardpro.com",
  "git_repository": "github.com/jdtoon/agencycardpro",
  "git_branch": "master",
  "dockerfile": "src/Dockerfile",
  "build_context": "src",
  "ports_mappings": ["8080:8080"],
  "health_check_enabled": true,
  "health_check_path": "/health",
  "health_check_interval": 30
}
```

### 2. Cloudflare API

For DNS management (subdomains):

```
Base URL: https://api.cloudflare.com/client/v4
Auth: Bearer token
```

**Key Operations:**

```json
// Create DNS record for subdomain
POST /zones/{zone_id}/dns_records
{
  "type": "A",
  "name": "acme.agencycardpro.com",
  "content": "SERVER_IP",
  "proxied": true
}

// Or CNAME to Coolify's wildcard
POST /zones/{zone_id}/dns_records
{
  "type": "CNAME",
  "name": "acme",
  "content": "apps.yourserver.com",
  "proxied": true
}
```

### 3. Peach Payments API (for payments)

South African payment service provider with recurring payment support.

```
Base URL: https://secure.peachpayments.com/v1 (production)
         https://testsecure.peachpayments.com/v1 (sandbox)
Docs: https://developer.peachpayments.com/
```

**Key Concepts:**

| Feature | Description |
|---------|-------------|
| Checkout | Hosted/Embedded payment page |
| Card Tokenisation | Store card for recurring (`createRegistration: true`) |
| Recurring API | Charge stored cards on schedule |
| Webhooks | Payment status notifications |

**Flow for Subscriptions:**

1. **Initial Signup** - Redirect to Peach Checkout with `createRegistration: true`
2. **Store Registration ID** - Save the `registrationId` (tokenised card) 
3. **Recurring Charges** - Use Recurring API to charge the stored card monthly
4. **Handle Webhooks** - Update subscription status on payment success/failure

**Checkout Request (Initial Payment + Tokenisation):**

```json
POST /v2/checkout
Headers:
  Authorization: Bearer {access_token}
  Referer: https://yourdomain.com

{
  "authentication.entityId": "{channel_id}",
  "merchantTransactionId": "sub_12345678",
  "amount": 99.00,
  "currency": "ZAR",
  "paymentType": "DB",
  "createRegistration": true,
  "shopperResultUrl": "https://deployhub.com/billing/callback",
  "notificationUrl": "https://deployhub.com/webhooks/peach",
  "customer.email": "client@example.com",
  "customer.givenName": "John",
  "customer.surname": "Doe"
}
```

**Recurring Payment (Charge Stored Card):**

```json
POST /v1/registrations/{registrationId}/payments
Headers:
  Authorization: Bearer {access_token}

{
  "authentication.entityId": "{recurring_entity_id}",
  "amount": 99.00,
  "currency": "ZAR",
  "paymentType": "DB",
  "merchantTransactionId": "inv_20251204_001",
  "standingInstruction.type": "RECURRING",
  "standingInstruction.mode": "REPEATED",
  "standingInstruction.source": "MIT"
}
```

**Webhook Payload:**

```json
{
  "type": "PAYMENT",
  "payload": {
    "id": "8ac7a4a18...",
    "merchantTransactionId": "inv_20251204_001",
    "amount": "99.00",
    "currency": "ZAR",
    "result": {
      "code": "000.100.110",
      "description": "Request successfully processed"
    }
  },
  "signature": "..."
}
```

**Response Codes:**

| Pattern | Meaning |
|---------|---------|
| `000.000.xxx` | Success |
| `000.100.xxx` | Success (async) |
| `800.xxx.xxx` | Rejected by bank |
| `900.xxx.xxx` | System error |

### 4. GitHub API (optional)

For triggering deployments on push:

```
Webhook: POST /webhooks/github
Events: push, release
```

---

## Core Services Specification

### 1. TenantProvisioningService

**Purpose:** Orchestrate end-to-end tenant creation

```csharp
public interface ITenantProvisioningService
{
    Task<Tenant> ProvisionTenantAsync(CreateTenantRequest request);
    Task<bool> DeprovisionTenantAsync(int tenantId);
    Task<Tenant> UpdateTenantAsync(int tenantId, UpdateTenantRequest request);
}

public class CreateTenantRequest
{
    public int ProductId { get; set; }
    public string Name { get; set; }
    public string Subdomain { get; set; }
    public string AdminEmail { get; set; }
    public string AdminName { get; set; }
    public string Tier { get; set; } // Starter, Professional, Enterprise
    public Dictionary<string, string>? CustomEnvVars { get; set; }
}
```

**Provisioning Flow:**

```
1. Validate subdomain availability
2. Select target server (least allocated memory)
3. Create Cloudflare DNS record
4. Create Coolify project (if not exists for this product)
5. Create Coolify application
6. Set environment variables (merge product defaults + custom)
7. Trigger initial deployment
8. Wait for healthy status
9. Send onboarding email to admin
10. Create subscription record
```

### 2. CoolifyApiClient

**Purpose:** Wrapper for Coolify REST API

```csharp
public interface ICoolifyApiClient
{
    Task<CoolifyProject> CreateProjectAsync(string serverUrl, string token, CreateProjectRequest request);
    Task<CoolifyApplication> CreateApplicationAsync(string serverUrl, string token, CreateApplicationRequest request);
    Task<string> DeployApplicationAsync(string serverUrl, string token, string applicationUuid);
    Task<DeploymentStatus> GetDeploymentStatusAsync(string serverUrl, string token, string deploymentUuid);
    Task UpdateEnvironmentVariablesAsync(string serverUrl, string token, string applicationUuid, Dictionary<string, string> envVars);
    Task StartApplicationAsync(string serverUrl, string token, string applicationUuid);
    Task StopApplicationAsync(string serverUrl, string token, string applicationUuid);
    Task RestartApplicationAsync(string serverUrl, string token, string applicationUuid);
    Task<string> GetLogsAsync(string serverUrl, string token, string applicationUuid, int lines = 100);
    Task DeleteApplicationAsync(string serverUrl, string token, string applicationUuid);
}
```

### 3. CloudflareApiClient

**Purpose:** DNS management

```csharp
public interface ICloudflareApiClient
{
    Task<DnsRecord> CreateDnsRecordAsync(string zoneId, CreateDnsRecordRequest request);
    Task DeleteDnsRecordAsync(string zoneId, string recordId);
    Task<bool> SubdomainExistsAsync(string zoneId, string subdomain);
}
```

### 4. HealthCheckService

**Purpose:** Background service polling all tenant health endpoints

```csharp
public class HealthCheckBackgroundService : BackgroundService
{
    // Every 60 seconds:
    // 1. Get all active tenants
    // 2. For each tenant, call /health endpoint
    // 3. Record result in HealthCheck table
    // 4. If unhealthy for 3+ consecutive checks, send alert
    // 5. Update Tenant.LastHealthyAt
}
```

### 5. BillingService

**Purpose:** Subscription and payment management via Peach Payments

```csharp
public interface IBillingService
{
    Task<string> InitiateCheckoutAsync(int tenantId, int planId); // Returns redirect URL
    Task<Subscription> CreateSubscriptionAsync(int tenantId, string registrationId, int planId);
    Task<bool> ChargeRecurringAsync(int subscriptionId);
    Task HandleWebhookAsync(string payload, string signature);
    Task<Invoice> GenerateInvoiceAsync(int subscriptionId);
    Task SuspendForNonPaymentAsync(int tenantId);
    Task ReactivateAfterPaymentAsync(int tenantId);
}
```

### 6. PeachPaymentsService

**Purpose:** Peach Payments API wrapper

```csharp
public interface IPeachPaymentsService
{
    // Checkout flow (initial payment + card tokenisation)
    Task<CheckoutResponse> InitiateCheckoutAsync(CheckoutRequest request);
    Task<CheckoutStatus> GetCheckoutStatusAsync(string checkoutId);
    
    // Recurring payments (charge stored card)
    Task<PaymentResponse> ChargeRegistrationAsync(string registrationId, RecurringPaymentRequest request);
    
    // Webhook handling
    bool ValidateSignature(string payload, string signature);
    WebhookEvent ParseWebhook(string payload);
}

public class CheckoutRequest
{
    public string EntityId { get; set; }
    public string MerchantTransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "ZAR";
    public bool CreateRegistration { get; set; } = true;
    public string ShopperResultUrl { get; set; }
    public string NotificationUrl { get; set; }
    public CustomerInfo Customer { get; set; }
}
```

### 7. NotificationService

**Purpose:** Alerts and communications

```csharp
public interface INotificationService
{
    Task SendTenantProvisionedEmailAsync(Tenant tenant, string tempPassword);
    Task SendPaymentFailedEmailAsync(Tenant tenant);
    Task SendHealthAlertAsync(Tenant tenant, string issue);
    Task SendDeploymentFailedAlertAsync(Tenant tenant, Deployment deployment);
}
```

---

## User Interface Specification

### Dashboard

```
┌─────────────────────────────────────────────────────────────────┐
│ DeployHub                                    [User ▼] [Logout]  │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐           │
│  │ 47       │ │ 3        │ │ $4,250   │ │ 2        │           │
│  │ Active   │ │ Unhealthy│ │ MRR      │ │ Pending  │           │
│  │ Tenants  │ │ Tenants  │ │          │ │ Deploys  │           │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘           │
│                                                                  │
│  ┌─────────────────────────────────────┐ ┌───────────────────┐ │
│  │ Recent Deployments                  │ │ Health Alerts     │ │
│  │ ┌─────────────────────────────────┐ │ │ ⚠️ acme-clinic    │ │
│  │ │ ✅ acme-agency    2 min ago    │ │ │    Down 5 min     │ │
│  │ │ ✅ beta-clinic    15 min ago   │ │ │ ⚠️ demo-agency    │ │
│  │ │ ❌ test-agency    1 hr ago     │ │ │    Slow response  │ │
│  │ └─────────────────────────────────┘ │ └───────────────────┘ │
│  └─────────────────────────────────────┘                        │
│                                                                  │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │ Server Utilization                                          ││
│  │ hetzner-prod-01: [████████████░░░░] 75% (6GB/8GB)          ││
│  │ hetzner-prod-02: [██████░░░░░░░░░░] 40% (6.4GB/16GB)       ││
│  │ hetzner-prod-03: [████░░░░░░░░░░░░] 25% (8GB/32GB)         ││
│  └─────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────┘
```

### Tenant List

```
┌─────────────────────────────────────────────────────────────────┐
│ Tenants                          [+ New Tenant] [Filter ▼]      │
├─────────────────────────────────────────────────────────────────┤
│ Search: [________________] Product: [All ▼] Status: [All ▼]    │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │ 🏢 Acme Travel Agency                                       │ │
│ │ AgencyCardPro │ acme.agencycardpro.com │ 🟢 Healthy         │ │
│ │ Professional │ $99/mo │ Paid until Dec 31                   │ │
│ │ [View] [Deploy] [Settings] [Logs] [Suspend]                 │ │
│ └─────────────────────────────────────────────────────────────┘ │
│                                                                  │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │ 🏥 City Medical Clinic                                      │ │
│ │ ClinicDiary │ citymed.clinicdiary.com │ 🟢 Healthy          │ │
│ │ Starter │ $49/mo │ Paid until Dec 15                        │ │
│ │ [View] [Deploy] [Settings] [Logs] [Suspend]                 │ │
│ └─────────────────────────────────────────────────────────────┘ │
│                                                                  │
│ [< Prev] Page 1 of 5 [Next >]                                   │
└─────────────────────────────────────────────────────────────────┘
```

### New Tenant Modal

```
┌─────────────────────────────────────────────────────────────────┐
│ Create New Tenant                                          [X]  │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│ Product:        [AgencyCardPro ▼]                               │
│                                                                  │
│ ─── Client Information ───                                      │
│ Company Name:   [________________________]                      │
│ Contact Name:   [________________________]                      │
│ Contact Email:  [________________________]                      │
│ Contact Phone:  [________________________]                      │
│                                                                  │
│ ─── Deployment Settings ───                                     │
│ Subdomain:      [________].agencycardpro.com                   │
│                 ✓ Available                                     │
│ Server:         [Auto-select (recommended) ▼]                   │
│ Plan:           ○ Starter ($49/mo)                             │
│                 ● Professional ($99/mo)                         │
│                 ○ Enterprise ($199/mo)                          │
│                                                                  │
│ ─── Admin Account ───                                           │
│ Admin Email:    [________________________] (login email)        │
│ Admin Name:     [________________________]                      │
│                                                                  │
│ ☐ Send welcome email with login instructions                    │
│ ☐ Start 14-day free trial                                       │
│                                                                  │
│                              [Cancel] [Create & Deploy]         │
└─────────────────────────────────────────────────────────────────┘
```

### Tenant Detail View

```
┌─────────────────────────────────────────────────────────────────┐
│ ← Back    Acme Travel Agency                    [⚙️] [🗑️]      │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│ ┌─────────────────┐ ┌─────────────────┐ ┌─────────────────┐    │
│ │ Status          │ │ Plan            │ │ Server          │    │
│ │ 🟢 Healthy      │ │ Professional    │ │ hetzner-prod-01 │    │
│ │ Last: 30s ago   │ │ $99/month       │ │ 1GB / 1 CPU     │    │
│ └─────────────────┘ └─────────────────┘ └─────────────────┘    │
│                                                                  │
│ ┌─────────────────────────────────────────────────────────────┐ │
│ │ Quick Actions                                                │ │
│ │ [🚀 Deploy Now] [🔄 Restart] [⏸️ Stop] [📋 View Logs]       │ │
│ │ [🔗 Open App] [👤 Login as Admin]                           │ │
│ └─────────────────────────────────────────────────────────────┘ │
│                                                                  │
│ [Overview] [Deployments] [Environment] [Billing] [Logs]         │
│ ────────────────────────────────────────────────────────────── │
│                                                                  │
│ URL: https://acme.agencycardpro.com                             │
│ Created: Nov 15, 2025                                           │
│ Last Deploy: Dec 4, 2025 (2 hours ago)                         │
│                                                                  │
│ Contact: John Smith (john@acmetravel.com)                       │
│ Phone: +1 555-123-4567                                          │
│                                                                  │
│ ─── Recent Health Checks ───                                    │
│ ✅ 10:30:00  200 OK   45ms                                      │
│ ✅ 10:29:00  200 OK   52ms                                      │
│ ✅ 10:28:00  200 OK   48ms                                      │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## Background Jobs

| Job | Schedule | Purpose |
|-----|----------|---------|
| HealthCheckJob | Every 60s | Poll /health for all active tenants |
| BackupHealthCheckJob | Every 4h | Poll /Settings/Backup/Health for backup status |
| BillingRenewalJob | Daily 00:00 | Process subscription renewals |
| PaymentRetryJob | Daily 09:00 | Retry failed payments |
| UsageAggregationJob | Hourly | Calculate resource usage per tenant |
| CleanupJob | Daily 02:00 | Remove old health checks, logs |
| AlertDigestJob | Daily 08:00 | Send daily summary of issues |

---

## Configuration

```json
{
  "DeployHub": {
    "AdminEmail": "admin@yourdomain.com",
    "DefaultDomain": "yourdomain.com",
    
    "Products": {
      "AgencyCardPro": {
        "Domain": "agencycardpro.com",
        "CloudflareZoneId": "xxx"
      },
      "ClinicDiary": {
        "Domain": "clinicdiary.com", 
        "CloudflareZoneId": "yyy"
      }
    },
    
    "Cloudflare": {
      "ApiToken": "xxx"
    },
    
    "PeachPayments": {
      "BaseUrl": "https://secure.peachpayments.com",
      "EntityId": "xxx",
      "RecurringEntityId": "yyy",
      "AccessToken": "xxx",
      "WebhookSecret": "xxx",
      "Currency": "ZAR"
    },
    
    "GitHub": {
      "PersonalAccessToken": "ghp_xxx"
    },
    
    "Notifications": {
      "SmtpHost": "email-smtp.eu-west-1.amazonaws.com",
      "SmtpPort": 587,
      "SmtpUsername": "xxx",
      "SmtpPassword": "xxx",
      "FromEmail": "noreply@yourdomain.com"
    },
    
    "HealthCheck": {
      "IntervalSeconds": 60,
      "TimeoutSeconds": 10,
      "UnhealthyThreshold": 3
    }
  }
}
```

---

## Security Considerations

1. **API Token Storage:** All Coolify/Cloudflare/Stripe tokens encrypted at rest
2. **Tenant Isolation:** Each tenant in separate container, no shared database
3. **Access Control:** Role-based (Admin, Operator, Viewer)
4. **Audit Trail:** Log all provisioning/billing/deployment actions
5. **Secret Rotation:** Support rotating Coolify tokens without downtime

---

## Implementation Phases

### Phase 1: Core Infrastructure (Week 1-2)
- [ ] Database schema and migrations
- [ ] CoolifyApiClient implementation
- [ ] CloudflareApiClient implementation
- [ ] Basic tenant provisioning flow
- [ ] Health check polling

### Phase 2: UI & Management (Week 3-4)
- [ ] Dashboard with stats
- [ ] Tenant list with filtering
- [ ] Tenant CRUD operations
- [ ] Deployment triggering and logs
- [ ] Environment variable management

### Phase 3: Billing Integration (Week 5-6)
- [ ] Peach Payments integration
- [ ] Checkout flow with card tokenisation
- [ ] Recurring payment processing
- [ ] Webhook handling
- [ ] Invoice generation
- [ ] Suspension/reactivation flow

### Phase 4: Monitoring & Alerts (Week 7)
- [ ] Health check dashboard
- [ ] Email alerts for issues
- [ ] Deployment failure notifications
- [ ] Daily digest emails

### Phase 5: Polish & Automation (Week 8)
- [ ] GitHub webhook for auto-deploy
- [ ] Bulk operations (deploy all, restart all)
- [ ] Resource usage graphs
- [ ] API for external integrations

---

## Tech Stack Recommendation

| Component | Technology |
|-----------|------------|
| Framework | ASP.NET Core 9.0 (same as your apps) |
| Database | SQLite (consistent with your apps) or PostgreSQL |
| ORM | EF Core |
| UI | **MVC + Swap.Htmx** (same pattern as AgencyCardPro/ClinicDiary) |
| Background Jobs | Custom BackgroundService (simple, no external dependency) |
| HTTP Client | Typed HttpClient with IHttpClientFactory |
| Payments | **Peach Payments** (South African PSP) |
| Email | AWS SES (you already use this) |

---

## Swap.Htmx Architecture

> **Template:** Use `dotnet new swap-modular -n DeployHub` to scaffold
> **Repo:** https://github.com/jdtoon/swap/tree/develop/templates/swap-modular

### Development Rules (from MASTER.md)

**All UI updates flow through the server returning HTML partials.** JavaScript only for:
- DOM state that cannot round-trip (scroll position, focus)
- Third-party integrations

**NEVER use JavaScript for:**
- ❌ `fetch()` calls - use `hx-get`/`hx-post`
- ❌ DOM manipulation - return a partial
- ❌ Show/hide logic - use server-rendered conditionals or `<details>`
- ❌ Form validation - use server validation + `<swap-validation>`

### Project Structure

```
DeployHub/
├── src/
│   ├── Controllers/                 # Shared controllers (Home, Auth)
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   ├── Configurations/          # EF Core entity configurations
│   │   └── Seeding/                 # Initial data seeding
│   ├── Infrastructure/
│   │   ├── ApplicationBuilderExtensions.cs
│   │   ├── ModuleViewLocationExpander.cs
│   │   ├── ServiceCollectionExtensions.cs
│   │   └── InvariantDecimalModelBinder.cs
│   ├── Modules/
│   │   ├── Tenants/                 # Tenant management module
│   │   │   ├── Controllers/
│   │   │   │   └── TenantsController.cs
│   │   │   ├── Entities/
│   │   │   │   └── Tenant.cs
│   │   │   ├── Events/
│   │   │   │   ├── TenantsEvents.cs
│   │   │   │   └── TenantsEventConfig.cs
│   │   │   ├── Services/
│   │   │   │   └── TenantProvisioningService.cs
│   │   │   └── Views/
│   │   │       ├── Index.cshtml
│   │   │       ├── _List.cshtml
│   │   │       ├── _ListItem.cshtml
│   │   │       ├── _CreateModal.cshtml
│   │   │       ├── _DetailModal.cshtml
│   │   │       ├── ViewSources.cs
│   │   │       └── ElementSources.cs
│   │   ├── Servers/                 # Server management module
│   │   ├── Products/                # Product configuration module
│   │   ├── Billing/                 # Subscription & payment module
│   │   ├── Monitoring/              # Health check & alerts module
│   │   └── Deployments/             # Deployment history module
│   ├── Services/
│   │   ├── CoolifyApiClient.cs
│   │   ├── CloudflareApiClient.cs
│   │   ├── PeachPaymentsService.cs
│   │   └── NotificationService.cs
│   ├── Views/
│   │   ├── Shared/
│   │   │   ├── _Layout.cshtml
│   │   │   └── _ModalContainer.cshtml
│   │   └── Home/
│   │       └── Index.cshtml         # Dashboard
│   └── wwwroot/
│       ├── css/
│       └── js/
├── tests/
│   └── DeployHub.Tests.csproj
└── docker-compose.yml
```

### Controller Pattern

```csharp
// Modules/Tenants/Controllers/TenantsController.cs
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;
using DeployHub.Modules.Tenants.Events;
using DeployHub.Modules.Tenants.Views;

namespace DeployHub.Modules.Tenants.Controllers;

public class TenantsController : SwapController
{
    private readonly ITenantProvisioningService _provisioningService;
    
    public TenantsController(ITenantProvisioningService provisioningService)
    {
        _provisioningService = provisioningService;
    }

    // Full page (boosted nav)
    public async Task<IActionResult> Index()
    {
        var tenants = await _provisioningService.GetAllTenantsAsync();
        return SwapView(tenants);
    }

    // Partial list refresh
    [HttpGet]
    public async Task<IActionResult> List(TenantFilterDto filter)
    {
        var tenants = await _provisioningService.GetFilteredTenantsAsync(filter);
        return PartialView(TenantsViews.Partials.List, tenants);
    }

    // Modal for creating tenant
    [HttpGet]
    public async Task<IActionResult> CreateModal()
    {
        var products = await _provisioningService.GetProductsAsync();
        return PartialView(TenantsViews.Partials.CreateModal, new CreateTenantViewModel { Products = products });
    }

    // Create tenant - returns toast + triggers event
    [HttpPost]
    public async Task<IActionResult> Create(CreateTenantDto dto)
    {
        if (!ModelState.IsValid)
            return PartialView(TenantsViews.Partials.CreateModal, dto);
            
        await _provisioningService.ProvisionTenantAsync(dto);
        
        return SwapResponse()
            .WithSuccessToast("Tenant provisioning started!")
            .WithTrigger(TenantsEvents.Tenant.Created)
            .Build();
    }

    // Deploy tenant
    [HttpPost]
    public async Task<IActionResult> Deploy(int id)
    {
        await _provisioningService.TriggerDeploymentAsync(id);
        
        return SwapResponse()
            .WithInfoToast("Deployment triggered")
            .WithTrigger(TenantsEvents.Deployment.Started, new { tenantId = id })
            .Build();
    }
}
```

### Event-Driven Refreshes

```csharp
// Modules/Tenants/Events/TenantsEvents.cs
using Swap.Htmx.Attributes;

namespace DeployHub.Modules.Tenants.Events;

[SwapEventSource]
public static partial class TenantsEvents
{
    public static partial class Tenant
    {
        public const string Created = "tenant:created";
        public const string Updated = "tenant:updated";
        public const string Deleted = "tenant:deleted";
        public const string StatusChanged = "tenant:status-changed";
    }
    
    public static partial class Deployment
    {
        public const string Started = "deployment:started";
        public const string Completed = "deployment:completed";
        public const string Failed = "deployment:failed";
    }
}

// Modules/Tenants/Events/TenantsEventConfig.cs
using Swap.Htmx.Events;
using DeployHub.Modules.Tenants.Views;

namespace DeployHub.Modules.Tenants.Events;

public class TenantsEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // When tenant created/updated/deleted, refresh the list
        events.When(TenantsEvents.Tenant.Created)
            .RefreshTarget(TenantsElements.TenantList, "/Tenants/List");
            
        events.When(TenantsEvents.Tenant.Updated)
            .RefreshTarget(TenantsElements.TenantList, "/Tenants/List");
            
        events.When(TenantsEvents.Tenant.Deleted)
            .RefreshTarget(TenantsElements.TenantList, "/Tenants/List");
    }
}
```

### View Partials

```html
<!-- Modules/Tenants/Views/Index.cshtml -->
@model IEnumerable<Tenant>
@{
    ViewData["Title"] = "Tenants";
}

<header class="page-header">
    <h1>Tenants</h1>
    <button hx-get="@Url.Action("CreateModal")" 
            hx-target="#modal-container" 
            class="btn btn-primary">
        + New Tenant
    </button>
</header>

<div class="filters">
    <input type="search" 
           name="search" 
           placeholder="Search tenants..."
           hx-get="@Url.Action("List")"
           hx-target="#@TenantsElements.TenantList"
           hx-trigger="input changed delay:300ms" />
           
    <select name="productId"
            hx-get="@Url.Action("List")"
            hx-target="#@TenantsElements.TenantList"
            hx-include="[name='search']">
        <option value="">All Products</option>
        @foreach (var p in ViewBag.Products)
        {
            <option value="@p.Id">@p.Name</option>
        }
    </select>
</div>

<div id="@TenantsElements.TenantList"
     hx-get="@Url.Action("List")"
     hx-trigger="@TenantsEvents.Tenant.Created from:body, 
                 @TenantsEvents.Tenant.Updated from:body,
                 @TenantsEvents.Tenant.Deleted from:body">
    @await Html.PartialAsync(TenantsViews.Partials.List, Model)
</div>
```

```html
<!-- Modules/Tenants/Views/_ListItem.cshtml -->
@model Tenant

<div class="tenant-card" id="tenant-@Model.Id">
    <div class="tenant-header">
        <span class="status-badge status-@Model.Status.ToString().ToLower()">
            @Model.Status
        </span>
        <h3>@Model.Name</h3>
        <span class="product-tag">@Model.Product.Name</span>
    </div>
    
    <div class="tenant-details">
        <a href="https://@Model.Subdomain.@Model.Product.Domain" target="_blank">
            🔗 @Model.Subdomain.@Model.Product.Domain
        </a>
        <span>📍 @Model.Server.Name</span>
        <span>💰 @Model.Subscription?.Plan.Name ?? "No Plan"</span>
    </div>
    
    <div class="tenant-actions">
        <button hx-post="@Url.Action("Deploy", new { id = Model.Id })"
                hx-swap="none"
                class="btn btn-sm">
            🚀 Deploy
        </button>
        <button hx-post="@Url.Action("Restart", new { id = Model.Id })"
                hx-swap="none"
                class="btn btn-sm">
            🔄 Restart
        </button>
        <button hx-get="@Url.Action("DetailModal", new { id = Model.Id })"
                hx-target="#modal-container"
                class="btn btn-sm">
            ⚙️ Settings
        </button>
    </div>
</div>
```

---

## Estimated Effort

| Phase | Effort |
|-------|--------|
| Phase 1 | 40 hours |
| Phase 2 | 30 hours |
| Phase 3 | 25 hours |
| Phase 4 | 15 hours |
| Phase 5 | 15 hours |
| **Total** | **~125 hours (3-4 weeks full-time)** |

---

## Alternative: Stay Manual?

**When manual management is fine:**
- < 10 clients total
- < 3 new clients per month
- You enjoy the hands-on control
- Billing handled separately (invoices, bank transfer)

**When DeployHub becomes valuable:**
- 10+ clients
- Recurring billing automation needed
- Multiple people managing deployments
- Need audit trail for compliance
- Want to offer self-service to clients

**Recommendation:** Start DeployHub when you hit ~15 clients or when manual billing becomes a burden. Until then, Coolify UI + spreadsheet tracking works fine.
