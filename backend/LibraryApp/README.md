# LibraryApp ASP.NET Core API

.NET 8 MVC Web API, EF Core 8, SQL Server, JWT Bearer authentication, and CORS.

## Setup

1. Install the .NET 8 SDK and SQL Server.
2. Configure `ConnectionStrings:DefaultConnection` and the allowed frontend origins in a local configuration source.
3. Set a random JWT signing key of at least 32 bytes using the `Jwt__Key` environment variable; do not store the key in `appsettings.json`.
4. From this directory, restore and run the API:

   ```powershell
   dotnet restore
   $env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
   dotnet run --project LibraryApp.Api --urls http://localhost:5000
   ```

Apply EF migrations only to a new, empty database:

```powershell
$env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet ef database update --project LibraryApp.Api
```

For an existing database, inspect its schema and migration history first. The initial migration creates tables and is not an automatic baseline for an existing schema. The application does not apply migrations on startup.

## API access

- `POST /api/auth/register` creates a `User`; `POST /api/auth/login` returns a Bearer token.
- GET literature, authors, and genres endpoints are public.
- POST, PUT, and DELETE endpoints require the `Admin` or `Librarian` role.
- There is no API for assigning elevated roles, and no library/ownership model yet.
- Literature requests resolve authors and genres by name rather than database ID.

No automated API test project is currently configured.
