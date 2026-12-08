# LibraryApp ASP.NET Core API

.NET 8 MVC-style Web API, EF Core, SQL Server 2019, JWT bearer auth, CORS.

## Setup
1. Install .NET 8 SDK and SQL Server 2019.
2. Edit `LibraryApp.Api/appsettings.json`: set the SQL connection string, a random JWT key of at least 32 bytes, and your exact React origin(s).
3. From this folder:
   ```bash
   dotnet restore
   dotnet tool install --global dotnet-ef --version 8.0.0
   dotnet ef migrations add InitialCreate --project LibraryApp.Api
   dotnet ef database update --project LibraryApp.Api
   dotnet run --project LibraryApp.Api
   ```
4. Open the Swagger URL printed by `dotnet run`.

## Auth
- `POST /api/auth/register` with `{ "userName": "reader", "password": "StrongPassword1!" }`
- `POST /api/auth/login` with same shape; response includes `accessToken`.
- Send `Authorization: Bearer <accessToken>` for all `/api/literature`, `/api/authors`, and `/api/genres` endpoints.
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
