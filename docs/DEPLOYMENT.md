# AgencyCardPro Deployment Guide

> **Deployment Platform:** Coolify (self-hosted PaaS)
> **SSL/TLS:** Cloudflare + Let's Encrypt (via Caddy)
> **Architecture:** Single-tenant (one deployment per customer)

---

## Deployment Architecture

```
┌─────────────────────────────────────────────────────────┐
│                     Cloudflare                          │
│  (DNS, SSL termination, DDoS protection, caching)       │
└─────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────┐
│                       Coolify                            │
│  ┌─────────────────┐  ┌─────────────────┐               │
│  │ Tenant A        │  │ Tenant B        │  ...          │
│  │ ┌─────────────┐ │  │ ┌─────────────┐ │               │
│  │ │ Container   │ │  │ │ Container   │ │               │
│  │ │ (Caddy+App) │ │  │ │ (Caddy+App) │ │               │
│  │ └─────────────┘ │  │ └─────────────┘ │               │
│  │ Volumes:        │  │ Volumes:        │               │
│  │ - sqlite-data   │  │ - sqlite-data   │               │
│  │ - key-storage   │  │ - key-storage   │               │
│  └─────────────────┘  └─────────────────┘               │
└─────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────┐
│                   Cloudflare R2                          │
│  (Backup storage - shared bucket with tenant prefixes)   │
│  backups/tenant-a/...  backups/tenant-b/...             │
└─────────────────────────────────────────────────────────┘
```

---

## Per-Tenant Configuration

Each tenant deployment requires these environment variables in Coolify:

### Required
```env
# Environment
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080
DOTNET_RUNNING_IN_CONTAINER=true

# Database (uses Docker volumes)
ConnectionStrings__DefaultConnection=Data Source=/app/data/agencycardpro.db
ConnectionStrings__AuditConnection=Data Source=/app/data/audit.db
```

### Backup Configuration (Recommended)
```env
# Cloudflare R2 - use unique prefix per tenant
CloudflareR2Settings__AccessKey=your-access-key
CloudflareR2Settings__SecretKey=your-secret-key
CloudflareR2Settings__BucketName=agencycardpro-backups
CloudflareR2Settings__Endpoint=https://account-id.r2.cloudflarestorage.com
CloudflareR2Settings__BackupPrefix=backups/tenant-name
```

### Docker Volumes
- `sqlite-data` → `/app/data` (databases)
- `key-storage` → `/app/keys` (Data Protection keys)

---

## Cloudflare Configuration

### DNS
For each tenant, create an A or CNAME record pointing to the Coolify server:
```
tenant-name.agencycardpro.co.za → Coolify Server IP
```

### SSL/TLS
- **Mode:** Full (strict)
- Let's Encrypt certificates are auto-provisioned by Coolify/Caddy

### Recommended Cloudflare Settings
- **Always Use HTTPS:** On
- **Minimum TLS Version:** 1.2
- **Automatic HTTPS Rewrites:** On
- **Browser Cache TTL:** 4 hours (for static assets)
- **Caching Level:** Standard

### Security Headers (Cloudflare Page Rules or Transform Rules)
```
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Referrer-Policy: strict-origin-when-cross-origin
```

---

## Health Monitoring

### Built-in Health Check
Each deployment exposes a health endpoint:
```
GET https://tenant.agencycardpro.co.za/health
```

Response:
```json
{
  "status": "Healthy",
  "checks": [
    { "name": "database", "status": "Healthy", "duration": 1.23 }
  ]
}
```

### Backup Health Check
```
GET https://tenant.agencycardpro.co.za/Backup/Health
```

Response:
```json
{
  "healthy": true,
  "lastMainBackup": "2024-12-02-12-00-00",
  "lastKeysBackup": "2024-12-02-12-00-00",
  "mainBackupCount": 30,
  "keysBackupCount": 5,
  "timestamp": "2024-12-02T16:00:00Z"
}
```

### Recommended: External Monitoring
Set up monitoring with UptimeRobot, Pingdom, or similar:
- Monitor `/health` endpoint every 5 minutes
- Alert on non-200 response or timeout
- Monitor `/Backup/Health` daily

---

## Rate Limiting

Built-in rate limiting protects against abuse:

| Policy | Limit | Use Case |
|--------|-------|----------|
| `fixed` | 100 req/min | Global default |
| `auth` | 10 req/min | Login attempts |
| `pdf` | 20 req/min | PDF generation |

Rate limits are per-IP. Returns HTTP 429 when exceeded.

---

## Performance Optimizations

### SQLite
- **WAL Mode:** Automatically enabled on startup
- **Single-tenant:** No connection pooling needed (file-based)

### Response Compression
- Brotli (fastest) for modern browsers
- Gzip fallback for older browsers

### Static Asset Caching
- WebOptimizer bundles and minifies CSS/JS
- Consider Cloudflare caching for static assets

---

## Updating Deployments

### Via Coolify
1. Push changes to GitHub
2. Coolify auto-deploys (if configured) or manually trigger redeploy
3. Database migrations run automatically on startup

### Manual Docker Update
```bash
docker-compose pull
docker-compose up -d
```

### Rolling Back
1. In Coolify, select previous deployment version
2. Or restore database from R2 backup via Admin UI

---

## Backup Strategy

| What | Frequency | Retention | Location |
|------|-----------|-----------|----------|
| Main Database | On startup + 4hr | 30 copies (~5 days) | R2: `backups/{tenant}/` |
| Audit Database | On startup + 4hr | 30 copies (~5 days) | R2: `backups/{tenant}-audit/` |
| Data Protection Keys | On startup + 4hr | 5 copies | R2: `backups/{tenant}-keys/` |
| Audit Archives | Monthly | 20 files (~5 years) | R2: `audit-archives/` |

### Manual Backup
Admin users can trigger immediate backup at `/Backup`:
- Click "Backup Now"
- Or via CLI: Call the `/Backup/TriggerBackup` endpoint

### Restore
See [DISASTER_RECOVERY.md](./DISASTER_RECOVERY.md) for full restore procedures.

---

## Troubleshooting

### Container Won't Start
1. Check Coolify logs
2. Verify environment variables are set
3. Ensure volumes are mounted correctly

### Database Locked Errors
- SQLite WAL mode should prevent this
- If persistent, restart container
- Check for zombie processes

### Login Issues After Restart
- Data Protection keys may have changed
- Restore keys from R2 backup
- Users will need to re-login

### PDF Generation Fails
- PuppeteerSharp requires Chromium
- Dockerfile should include browser dependencies
- Check memory limits (PDF generation is resource-intensive)

---

## Security Checklist

- [ ] Unique R2 prefix per tenant
- [ ] Strong admin password on initial setup
- [ ] Cloudflare proxy enabled (hide origin IP)
- [ ] Regular backup verification
- [ ] Monitor failed login attempts in Audit Logs

---

*Last updated: December 2025*
