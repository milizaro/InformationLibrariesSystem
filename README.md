# InformationLibrariesSystem

Курсова інформаційна система для перегляду й пошуку літератури.

## Технологічний стек

- Frontend: React 19, TypeScript, Vite.
- Backend: ASP.NET Core 8 MVC Web API, Entity Framework Core 8.
- Database: SQL Server.
- Authentication: JWT Bearer; паролі зберігаються як хеші через ASP.NET Core Identity PasswordHasher.

Node.js потрібен для інструментів frontend; backend працює на .NET, не на Express.

## Запуск backend

Потрібні .NET 8 SDK і SQL Server. Налаштуйте `ConnectionStrings:DefaultConnection` у локальному `appsettings.json` або через environment variable. Задайте окремий випадковий JWT ключ у PowerShell:

```powershell
cd backend\LibraryApp\LibraryApp.Api
$env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet run --urls http://localhost:5000
```

Для нової порожньої бази задайте той самий ключ і запустіть міграції з каталогу `backend\LibraryApp`:

```powershell
cd backend\LibraryApp
$env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet ef database update --project LibraryApp.Api
```

Не запускайте міграції на наявній базі, доки не перевірені її схема та `__EFMigrationsHistory`: початкова міграція створює таблиці й не є автоматичним baseline для вже створеної БД. Міграції не виконуються автоматично під час старту застосунку.

## Запуск frontend

```powershell
cd frontend\information-libraries-system
npm ci
npm run dev
```

Vite proxy пересилає `/api` до `http://localhost:5000`. Для іншого API задайте `VITE_API_BASE_URL` у локальному `.env.local`.

Перевірки frontend:

```powershell
npm run build
npm run lint
```

Автоматизованого тестового проєкту чи frontend test script наразі немає.

## Наявні API та функціональність

- Публічне читання літератури, авторів і жанрів.
- Реєстрація та вхід із JWT.
- Зміни літератури, авторів і жанрів дозволені ролям `Admin` або `Librarian`; реєстрація створює лише `User`, а керування ролями окремим API не реалізовано.
- Сутності бібліотек, наявності примірників і перевірки доступу бібліотекаря до власної бібліотеки поки відсутні.

Зберігайте реальні connection strings і JWT ключі поза репозиторієм та не публікуйте їх.
