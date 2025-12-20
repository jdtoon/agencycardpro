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
- Cloudflare R2 credentials (required for production backups)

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

Recommended:
- Use a real mailbox you control for the tenant admin (or the client’s IT lead)
- Expect the initial password to be generated and printed to logs on first boot

### Email (SES)
- `EMAIL_FROM`
- `EMAIL_FROM_NAME`
- `AWS_REGION`
- `AWS_ACCESS_KEY`
- `AWS_SECRET_KEY`

### Backups (Cloudflare R2) — required for production
- `R2_ACCESS_KEY`
- `R2_SECRET_KEY`
- `R2_BUCKET_NAME`
- `R2_ENDPOINT`
- `R2_BACKUP_PREFIX` (set a unique prefix per client; example: `backups/acme-dmc`)

Recommended naming convention:
- `backups/{slug}` where `slug` is lowercase and stable (e.g. `acme-dmc`, `safari-adventures-za`)
- Do not reuse prefixes between clients

### Onboarding email
- `CLIENT_EMAIL`
- `CLIENT_NAME`
- `SEND_ONBOARDING_EMAIL` (`true|false`)

---

## 3.1) Coolify Template Checklist (Per Client)

This is a practical checklist for creating a new client service in Coolify.

### A) Coolify deployment type (Docker Compose)

You deploy using Docker Compose.

- In Coolify, create a new **Docker Compose** resource
- Point it at the repository root compose file: `docker-compose.yml`

### B) Ports / domain

The compose file exposes the app on container port `8080`.

- Ensure Coolify routes your domain to the service
- Healthcheck path: `/health`

### C) Persistent storage
You must persist BOTH data and keys:
- `/app/data` (SQLite DB files)
- `/app/keys` (ASP.NET Data Protection keys)

If these are not persisted, logins will break on redeploy and data will be lost.

### D) Required environment variables (how to set in Coolify)

With Docker Compose deployments in Coolify you typically set these values via:
- Coolify “Environment Variables” UI (recommended), OR
- a per-tenant `.env` file if you keep a `deploy/<tenant>/.env` alongside the compose

The root compose already wires many values through `${VAR}` defaults.

Minimal per client:

- `ASPNETCORE_ENVIRONMENT=Production`
- `ASPNETCORE_URLS=http://+:8080`
- `DOTNET_RUNNING_IN_CONTAINER=true`

- `DefaultAdmin__Email=admin@agency.local` (change per client)
- `DefaultAdmin__FullName=Administrator` (change per client)

- `ConnectionStrings__DefaultConnection=Data Source=/app/data/agencycardpro.db`
- `ConnectionStrings__AuditConnection=Data Source=/app/data/audit.db`

Reverse-proxy support (recommended):
- `ForwardedHeaders__Enabled=true`

Email (optional):
- `Email__Provider=SES`
- `Email__FromEmail=no-reply@agencycardpro.com`
- `Email__FromName=Agency Card Pro`
- `Email__AwsRegion=us-east-1`
- `Email__AwsAccessKey=`
- `Email__AwsSecretKey=`

Backups to Cloudflare R2 (required for production):
- `CloudflareR2Settings__AccessKey=`
- `CloudflareR2Settings__SecretKey=`
- `CloudflareR2Settings__BucketName=`
- `CloudflareR2Settings__Endpoint=https://<account-id>.r2.cloudflarestorage.com`
- `CloudflareR2Settings__BackupPrefix=backups/<client-slug>`

Onboarding email trigger (optional):
- `Onboarding__ClientEmail=`
- `Onboarding__ClientName=`
- `Onboarding__SendOnboardingEmail=true`

### D) Domains / HTTPS
- Attach the client subdomain in Coolify
- Ensure HTTPS is enabled at the proxy

### E) First-boot verification (5 minutes)
- Confirm `/health` is `Healthy`
- Check logs for the initial admin password (first boot only)
- Login and change password
- Download a quote PDF
- Send a test email (if configured)

---

## 3.2) Forwarded Headers (Important)

When running behind Coolify (reverse proxy):
- the app must respect `X-Forwarded-Proto` so cookies are marked `Secure` and redirects use `https`

This project enables forwarded headers by default in Production.
To disable (only if you expose the container directly):
- `ForwardedHeaders__Enabled=false`

---

## 4) Provisioning a New Client (Standard Operating Procedure)

You said you deploy with **Coolify using the root `docker-compose.yml`** and set **per-resource environment variables** in Coolify.

Use this env-var template for each client resource:

- `deploy/coolify-root-compose-env.example`

If you ever want a folder-per-client approach later, you can also use:
- `deploy/tenant-template/`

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
- change password immediately (required)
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
- Confirm you have R2 backups configured (required for production). If this is a non-production environment, take a manual snapshot instead.

### Step 2 — Backup before upgrade
Production:

- Ensure the latest R2 backup exists for the tenant prefix before proceeding.

Non-production:

- Stop the app
- Copy the SQLite volume content to a safe location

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
