# AgencyCardPro — Disaster Recovery (Per-Client)

This is the recovery procedure for a **single client deployment**.

**What you must be able to restore:**
- Main SQLite DB (`agencycardpro.db`)
- Audit SQLite DB (`audit.db`) if used
- ASP.NET Data Protection keys (so auth cookies remain decryptable)

---

## 1) Recovery Scenarios

### A. Accidental data deletion / corruption
- Restore DB from last known-good backup

### B. Bad deployment / migration
- Restore DB + redeploy previous image

### C. Host failure
- Recreate deployment on new host, attach restored volumes

---

## 2) Where the data lives

In Docker deployments (see [docker-compose.yml](../docker-compose.yml)):
- `/app/data/agencycardpro.db`
- `/app/data/audit.db`
- `/app/keys/*.xml` (Data Protection keys)

These are persisted via Docker volumes.

---

## 3) Restore From Cloudflare R2 (Preferred)

### Step 1 — Stop the app
- `docker compose down`

### Step 2 — Identify backup objects
Locate:
- latest `backup-*.db` (main)
- latest `audit-backup-*.db` (audit, if present)
- latest `keys-*.zip`

All should be under the client prefix:
- `R2_BACKUP_PREFIX`
- `R2_BACKUP_PREFIX-audit`
- `R2_BACKUP_PREFIX-keys`

### Step 3 — Restore volumes
- Replace the files in the data volume with the backup `.db` files
- Replace the keys volume content with the unzipped `keys-*.zip` contents

### Step 4 — Start the app
- `docker compose up -d`

### Step 5 — Verify
- `GET /health`
- Login
- Open quotes and download a PDF

---

## 4) Manual Restore (If No R2)

### Step 1 — Stop the app
- `docker compose down`

### Step 2 — Restore DB files
Copy your saved `agencycardpro.db` and `audit.db` into the data volume location.

### Step 3 — Restore keys
Copy the saved key XML files back into the keys volume.

### Step 4 — Start and verify
- `docker compose up -d`
- validate `/health` and login

---

## 5) Notes on SQLite WAL Mode

The app enables WAL mode. For safe backups/restores:
- prefer backups that checkpoint WAL first
- restore both the main DB and any related WAL/shm files if present

The built-in backup service attempts WAL checkpointing before copying.

---

## 6) Post-incident checklist

- Confirm backups are still running
- Rotate any compromised secrets (SES/R2)
- Review logs for root cause
- Document incident timeline and mitigation
