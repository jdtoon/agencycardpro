# AgencyCardPro Disaster Recovery Guide

This document provides step-by-step instructions for recovering AgencyCardPro from a complete server failure.

## Overview

AgencyCardPro uses a multi-layer backup strategy with automatic initial backup on startup:

| Component | Backup Frequency | Retention | Location |
|-----------|-----------------|-----------|----------|
| Main Database | On startup + every 4 hours | 30 copies (~5 days) | R2: `backups/agencycardpro/` |
| Audit Database | On startup + every 4 hours | 30 copies (~5 days) | R2: `backups/agencycardpro-audit/` |
| Data Protection Keys | On startup + every 4 hours | 5 copies | R2: `backups/agencycardpro-keys/` |
| Audit Archives | Monthly | 20 files (~5 years) | R2: `audit-archives/` |

**Note:** Initial backup runs 30 seconds after application startup to ensure R2 has backups immediately.

## Prerequisites

Before disaster recovery, ensure you have:

1. **Cloudflare R2 credentials** (stored securely outside the system):
   - Access Key
   - Secret Key  
   - Bucket Name
   - Endpoint URL

2. **A new server** with:
   - Docker and Docker Compose installed
   - Network access to Cloudflare R2

3. **The docker-compose.yml** file (from git or a backup)

## Recovery Procedures

### Scenario 1: Complete Server Failure (Fresh Start)

#### Step 1: Provision New Server

```bash
# Install Docker (Ubuntu/Debian)
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh
sudo usermod -aG docker $USER

# Install Docker Compose
sudo apt-get install docker-compose-plugin
```

#### Step 2: Clone Repository or Create docker-compose.yml

```bash
git clone https://github.com/jdtoon/agencycardpro.git
cd agencycardpro
```

Or create `docker-compose.yml` manually with your configuration.

#### Step 3: Configure Environment

Create `.env` file or update `docker-compose.yml` with:

```env
CloudflareR2Settings__AccessKey=your-access-key
CloudflareR2Settings__SecretKey=your-secret-key
CloudflareR2Settings__BucketName=your-bucket
CloudflareR2Settings__Endpoint=https://your-account-id.r2.cloudflarestorage.com
CloudflareR2Settings__BackupPrefix=backups/agencycardpro
```

#### Step 4: Download Backups from R2

Using AWS CLI (configured for R2):

```bash
# Configure AWS CLI for R2
aws configure set aws_access_key_id YOUR_ACCESS_KEY
aws configure set aws_secret_access_key YOUR_SECRET_KEY

# Create directories
mkdir -p ./data ./keys

# List available backups
aws s3 ls s3://your-bucket/backups/agencycardpro/ --endpoint-url https://your-account-id.r2.cloudflarestorage.com

# Download latest main database backup
aws s3 cp s3://your-bucket/backups/agencycardpro/LATEST_BACKUP.db ./data/agencycardpro.db \
    --endpoint-url https://your-account-id.r2.cloudflarestorage.com

# Download latest audit database backup
aws s3 cp s3://your-bucket/backups/agencycardpro-audit/LATEST_BACKUP.db ./data/audit.db \
    --endpoint-url https://your-account-id.r2.cloudflarestorage.com

# Download and extract keys backup
aws s3 cp s3://your-bucket/backups/agencycardpro-keys/LATEST_KEYS.zip ./keys.zip \
    --endpoint-url https://your-account-id.r2.cloudflarestorage.com
unzip keys.zip -d ./keys/
rm keys.zip
```

#### Step 5: Start Application

```bash
docker-compose up -d
```

#### Step 6: Verify Recovery

1. Access the application at `https://your-domain`
2. Log in with existing credentials (keys must match for auth to work)
3. Verify data is present in the UI
4. Check `/health` endpoint returns healthy

### Scenario 2: Database Corruption (App Still Running)

If the app is still accessible:

1. Navigate to **Settings → Backup Management** (Admin only)
2. Click **Backup Now** to create a safety backup
3. Select the last known good backup
4. Click **Restore** and confirm

If the app is not accessible:

```bash
# Stop the container
docker-compose stop

# Replace database with backup
cp /path/to/backup.db ./data/agencycardpro.db

# Restart
docker-compose start
```

### Scenario 3: Auth/Session Issues

If users cannot log in after a restart:

1. The Data Protection keys may not match
2. Navigate to **Settings → Backup Management**
3. Restore keys from the most recent backup
4. Restart the application
5. Users may need to log in again

### Scenario 4: Audit Data Recovery

To restore historical audit data from archives:

```bash
# Download archive
aws s3 cp s3://your-bucket/audit-archives/audit-202411.db.gz ./audit-archive.db.gz \
    --endpoint-url https://your-account-id.r2.cloudflarestorage.com

# Decompress
gunzip audit-archive.db.gz

# Query with sqlite3
sqlite3 audit-archive.db "SELECT * FROM AuditLog LIMIT 10;"
```

## Backup Verification

### Manual Verification

Periodically verify backups are working:

```bash
# Check backup health endpoint
curl https://your-domain/Backup/Health
```

Expected response:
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

### Automated Monitoring (Recommended)

Set up external monitoring to:
1. Ping `/Backup/Health` every hour
2. Alert if `healthy: false`
3. Alert if `lastMainBackup` is older than 8 hours

## R2 Credentials Recovery

**CRITICAL**: R2 credentials are NOT backed up automatically (chicken-and-egg problem).

Store them securely in one of:
- Password manager (1Password, Bitwarden)
- Encrypted document
- Secure notes service

Required values to store:
```
AccessKey: XXXXX
SecretKey: YYYYY  
BucketName: agencycardpro-backups
Endpoint: https://account-id.r2.cloudflarestorage.com
```

## Recovery Time Estimates

| Scenario | Estimated Time |
|----------|---------------|
| Fresh server + full restore | 30-60 minutes |
| Database restore (in-app) | 5 minutes |
| Keys restore + restart | 10 minutes |

## Contact & Support

For issues with recovery:
1. Check application logs: `docker-compose logs -f`
2. Review R2 bucket contents directly
3. Contact system administrator

---

*Last updated: December 2024*
