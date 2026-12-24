# VarnaiOneAPI

Dedicated ASP.NET Core (.NET 10 LTS) Clean Architecture backend for **VarnaiOne** — the Varnai Ecosystem's personal & family wealth and health command center.

## Architecture
- **`src/VarnaiOne.Domain`**: Base contracts (`BaseEntity`, `IAuditableEntity`, `ISoftDeletable`, `IFamilyScoped`), `[EncryptedColumn]`, `MaskingHelper`, enums, and 38 entities across 13 SQL Server schemas.
- **`src/VarnaiOne.Application`**: Service abstractions (`ICurrentUserService`, `IEncryptionService`, `IAuditLogService`, `IVarnaiOneDbContext`), FluentValidation registration, and API response models.
- **`src/VarnaiOne.Infrastructure`**: `VarnaiOneDbContext` (EF Core 10 Code-First, Global `FamilyId` + Soft-Delete query filters, automatic audit/soft-delete enforcement, immutable `audit.ActivityLogs`), AES-256-GCM value converters, `JwtSigningKeyProvider`, and EF Core migrations.
- **`src/VarnaiOneAPI`**: Web API host with Serilog structured logging, `VarnaiAPI` JWT Bearer validation, ASP.NET Core Rate Limiting, strict CORS whitelist, security headers, global exception handling, audit logging middleware, SQL Server health check (`/health`), and Swagger/OpenAPI with Bearer auth (Development only).

## Required Secrets (Environment Variables / User Secrets)
Never commit real keys to `appsettings.json`.

### 1. Shared JWT Signing Key (must match `VarnaiAPI`)
```powershell
dotnet user-secrets --project src/VarnaiOneAPI set "JwtSettings:Secret" "<SAME_SECRET_AS_VARNAIAPI>"
# Production env var: JwtSettings__Secret
```

### 2. AES-256-GCM Master Encryption Key (Base64-encoded 32 bytes)
```powershell
# Generate a cryptographically strong 256-bit key:
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))

# Set via env var (recommended) or user-secrets in dev:
$env:VARNAIONE_ENCRYPTION_KEY = "<BASE64_32_BYTE_KEY>"
# Optional for key rotation (decrypts legacy ciphertexts):
# $env:VARNAIONE_ENCRYPTION_KEY_PREVIOUS = "<OLD_BASE64_32_BYTE_KEY>"
```

## Ecosystem Auth Contract (`VarnaiAPI`)
`VarnaiOneAPI` validates JWT Bearer tokens issued by `VarnaiAPI` (`ValidIssuer`, `ValidAudience`, `Secret` / optional `JwksUrl`) and extracts:
- `UserId` (`UserId`, `sub`, or `ClaimTypes.NameIdentifier`)
- `FamilyId` (`FamilyId`, `family_id`, or `familyId`) — required for tenant-scoped EF Core Global Query Filters (fails closed to `__UNAUTHENTICATED__` sentinel if missing).

> **Note:** Existing `VarnaiAPI` currently emits `UserId`, `ClaimTypes.Name`, `ClaimTypes.Role`, and `app_scope`. When integrating end-to-end login in Step 3/4, add the `FamilyId` claim to `VarnaiAPI`'s JWT token issuance for `VarnaiOne` users.

## Run in Development
```powershell
dotnet run --project src/VarnaiOneAPI --launch-profile Development
# Swagger UI: http://localhost:5290/swagger
# Health:     http://localhost:5290/health
```
