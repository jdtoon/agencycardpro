# AgencyCardPro — Deployment Runbook (Per-Client / Single-Tenant)

This product is operated as **one deployment per client** (single-tenant SaaS). Each client has:
- its own app container
- its own SQLite database volume
- its own Data Protection keys volume
- its own configuration (email, branding, backups)

This runbook standardizes **provisioning**, **upgrades**, and **operational checks**.

---

## 1) Deployment Model

### Recommended topology
- Reverse proxy (TLS termination) → App container (HTTP)
- Persistent volumes:
  - `/app/data` for SQLite (`agencycardpro.db`, `audit.db`)
  - `/app/keys` for ASP.NET Data Protection keys

### Why per-client deployments
- Clean data isolation
- Easy client-specific configuration
- Simple compliance story

---

## 2) Prerequisites

- Docker + Docker Compose
- A domain/subdomain per client
- Reverse proxy with TLS (Caddy / Nginx / Traefik)
- Optional: Cloudflare R2 credentials (for automated backups)

---

## 2.1) Coolify Notes (Recommended)

Coolify typically places your container behind a managed reverse proxy (commonly Traefik/Caddy).
In that setup:

- External traffic is HTTPS
- Internal traffic to the container is often HTTP
- Forwarded headers communicate the original scheme and client IP

This app enables forwarded headers by default in Production. If you need to override:

- `ForwardedHeaders__Enabled=true|false`

If you ever expose the container directly to the internet (not recommended), you should disable forwarded headers
or restrict trusted proxies.

---

## 3) Environment Variables (per client)

Your [docker-compose.yml](../docker-compose.yml) supports environment configuration. Recommended minimum per client:

### Identity / bootstrap
- `ADMIN_EMAIL`
- `ADMIN_FULLNAME`

### Email (SES)
- `EMAIL_FROM`
- `EMAIL_FROM_NAME`
- `AWS_REGION`
- `AWS_ACCESS_KEY`
- `AWS_SECRET_KEY`

### Backups (Cloudflare R2) — strongly recommended
- `R2_ACCESS_KEY`
- `R2_SECRET_KEY`
- `R2_BUCKET_NAME`
- `R2_ENDPOINT`
- `R2_BACKUP_PREFIX` (set a unique prefix per client; example: `backups/acme-dmc`)

### Onboarding email
- `CLIENT_EMAIL`
- `CLIENT_NAME`
- `SEND_ONBOARDING_EMAIL` (`true|false`)

---

## 4) Provisioning a New Client (Standard Operating Procedure)

### Step A — Create a client folder
Create a folder per client (recommended), e.g.:

- `deploy/acme-dmc/` containing:
  - a `docker-compose.yml` (copy of root compose, modified labels/ports)
  - a `.env` (client secrets and settings)

### Step B — Configure `.env`
Set all variables described above. Ensure `R2_BACKUP_PREFIX` is unique.

### Step C — Start container
From the client deploy folder:

- `docker compose up -d --build`

### Step D — First login
On first run, a default admin is created. You should:
- login
- change password immediately
- configure branding and master data
- validate PDF download and email sending

### Step E — Verify health and backups
- Confirm `/health` returns `Healthy`
- If R2 is configured, confirm that backups appear in the bucket under the client prefix

---

## 5) Upgrades (Repeatable and Safe)

**Goal:** upgrade with minimal downtime and a reliable rollback.

### Step 1 — Preflight
- Confirm the app is healthy: `GET /health`
- Confirm you have R2 backups configured OR take a manual snapshot

### Step 2 — Backup before upgrade (recommended)
If R2 backups are enabled, you can wait for the scheduled backup cycle.
Otherwise:
- stop the app
- copy the SQLite volume content to a safe location

### Step 3 — Deploy new version
- pull/build new image
- restart the container

On startup, the app applies EF Core migrations automatically.

### Step 4 — Post-upgrade verification
- Login
- Create/preview/download a PDF quote
- Send a test email (if SES configured)
- Verify key pages load and basic CRUD works

---

## 6) Rollback Strategy

Because migrations run on startup, rollback must be treated as:

- restore DB (and audit DB) from backup
- restore Data Protection keys (to keep logins stable)
- redeploy the previous app version

Full steps are in [DISASTER_RECOVERY.md](DISASTER_RECOVERY.md).

---

## 7) Production Hardening Checklist (Per Client)

- Reverse proxy configured for HTTPS
- Forwarded headers configured (X-Forwarded-For, X-Forwarded-Proto)
- Auth cookies marked `Secure` when behind TLS
- Backups enabled + verified
- Log retention and access controlled

---

## 8) Suggested Reverse Proxy Notes

Your proxy should send:
- `X-Forwarded-Proto: https`
- `X-Forwarded-For: <client-ip>`

If you expose the app directly to the internet **without** a proxy, disable forwarded headers trust or restrict it to known proxies.
