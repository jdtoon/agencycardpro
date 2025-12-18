# Tenant Template (Per-Client)

This folder is a copy/paste template for provisioning a new AgencyCardPro client.

If you prefer (recommended for Coolify), you can also deploy using the **root** `docker-compose.yml` and set per-client
environment variables in Coolify. See `deploy/coolify-root-compose-env.example`.

## How to use

1) Copy this folder
- Copy `deploy/tenant-template/` to `deploy/<client-slug>/`

2) Create the tenant env file
- Copy `.env.example` to `.env`
- Set `COMPOSE_PROJECT_NAME` to a unique slug (e.g. `acme-dmc`)
- Fill in SES/R2 credentials if used

3) Deploy

### Local / self-hosted Docker Compose
From inside `deploy/<client-slug>/`:
- `docker compose --env-file .env up -d --build`

### Coolify (Docker Compose)
- Create a new **Docker Compose** resource
- Point it at `deploy/<client-slug>/docker-compose.yml`
- Add environment variables from `deploy/<client-slug>/.env`
- Attach domain, enable HTTPS

## Important
- Persist `/app/data` and `/app/keys` (volumes are defined in compose)
- Keep `R2_BACKUP_PREFIX` unique per client
- On first boot, the admin password is generated and printed to logs
