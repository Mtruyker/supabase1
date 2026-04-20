# ServiceCenter DB in Docker

## Start

1. Copy `.env.example` to `.env` and set a strong password.
2. Run:

```powershell
docker compose up -d db
docker compose up --abort-on-container-exit db-init
```

## Connection

- Host: `localhost,14333`
- Database: `ServiceBitDB`
- User: `sa`
- Password: from `.env` (`MSSQL_SA_PASSWORD`)

## Stop

```powershell
docker compose down
```

## Recreate schema

```powershell
docker compose up --abort-on-container-exit db-init
```
