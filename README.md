# PaStudy

A learning platform: teachers run courses and set assignments and quizzes, students submit work and see their grades.

Angular 17, ASP.NET Core (.NET 10), MSSQL.

## Running

You need the .NET 10 SDK, Node.js 20 or newer and SQL Server.

1. Secrets (once, from the repository root):

   ```powershell
   dotnet user-secrets --project src/PavStudy.API set "ConnectionStrings:PaStudyConnection" "Server=localhost\SQLEXPRESS;Database=PaStudyDb;Trusted_Connection=True;TrustServerCertificate=True"
   dotnet user-secrets --project src/PavStudy.API set "Jwt:SecretKey" "<random string, 32 characters or more>"
   ```

   File uploads also need `CloudinarySettings:CloudName`, `CloudinarySettings:ApiKey` and `CloudinarySettings:ApiSecret`; Google sign-in needs `Google:ClientId`.

2. Database (needs `dotnet tool install --global dotnet-ef`):

   ```powershell
   dotnet ef database update --project src/PaStudy.Infrastructure --startup-project src/PavStudy.API
   ```

3. API on `https://localhost:5000`, Swagger at `/swagger`:

   ```powershell
   dotnet run --project src/PavStudy.API --launch-profile https
   ```

4. Frontend on `http://localhost:4200`:

   ```powershell
   cd src/PaStudy.Web/PaStudy.office
   npm ci
   npm start
   ```

5. An empty database has no groups, and a student cannot register without one. [docs/first-run.sql](docs/first-run.sql) creates a group and the first teacher; it explains itself.

## Documentation

- [Learning rules](docs/domain.md): roles, courses, quizzes, how points are counted
- [Backend architecture](docs/architecture.md) and [deviations from it](docs/architecture-deviations.md)
- [Testing](docs/testing.md): tools, commands, test scenarios
- [Design](docs/design/README.md)
- [Decisions](docs/decisions/README.md): why it is done this way
- [Issues](https://github.com/ZhalobaPav/PaStudy/issues): what we are working on

Automatic deployment is disabled: the site is moving to another host. The old process is in `.github/workflows/deploy.yml` and is switched off in GitHub Actions.
