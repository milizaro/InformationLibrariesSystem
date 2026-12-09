# LibraryApp ASP.NET Core API

.NET 8 MVC-style Web API, EF Core, SQL Server 2019, JWT bearer auth, CORS.

## Setup
1. Install .NET 8 SDK and SQL Server 2019.
2. Configure the SQL connection string and exact React origin(s). Set the JWT signing key through user secrets or the `Jwt__Key` environment variable (at least 32 bytes); do not store a real key in `appsettings.json`.
3. From this folder:
   ```bash
   dotnet restore
   dotnet ef database update --project LibraryApp.Api
   dotnet run --project LibraryApp.Api
   ```
   Run `database update` only against a new, empty database.
4. Open the Swagger URL printed by `dotnet run`.

The repository already contains an initial migration. The existing `LibrariesSystemDB` schema has no `__EFMigrationsHistory`, while EF reports that initial migration as pending. Do not run `dotnet ef database update` on that database until a baseline/reconciliation migration has been prepared and reviewed; the existing tables and data are preserved.

## Auth
- `POST /api/auth/register` with `{ "userName": "reader", "password": "StrongPassword1!" }`
- `POST /api/auth/login` with same shape; response includes `accessToken`.
- GET endpoints are public. Send `Authorization: Bearer <accessToken>` for POST, PUT, and DELETE endpoints.
- Registration is open in this starter. For a deployed system, consider restricting account creation or adding roles/admin approval.

## Literature request uses names, not IDs
```json
{
  "title": "Кобзар",
  "description": "Збірка поетичних творів",
  "author": "Тарас Шевченко",
  "genres": ["Поезія", "Класика"]
}
```
The API resolves full author name and genre names to internal database keys. Output DTO contains author and genre names. Full author name matching assumes `FirstName MiddleName LastName` with whitespace-separated parts; if duplicate full names are possible, use a distinct author display identifier or require separate name fields.

## Notes
- Author and genre endpoints also use names in their response DTOs and name-based routes; numeric keys remain internal to the database.
- CORS is not authentication; JWT protects API endpoints. Use HTTPS and keep the JWT signing key secret.
- This is a starter project; add production-grade rate limiting, refresh/revocation strategy, logging, and stricter account provisioning as appropriate.
