# PaStudy

Навчальна платформа: викладачі ведуть курси, дають завдання й тести, студенти здають роботи й бачать оцінки.

Angular 17, ASP.NET Core (.NET 10), MSSQL.

## Запуск

Потрібні .NET 10 SDK, Node.js 20 або новіший і SQL Server.

1. Секрети (один раз, з кореня репозиторію):

   ```powershell
   dotnet user-secrets --project src/PavStudy.API set "ConnectionStrings:PaStudyConnection" "Server=localhost\SQLEXPRESS;Database=PaStudyDb;Trusted_Connection=True;TrustServerCertificate=True"
   dotnet user-secrets --project src/PavStudy.API set "Jwt:SecretKey" "<випадковий рядок, від 32 символів>"
   ```

   Для завантаження файлів ще потрібні `CloudinarySettings:CloudName`, `CloudinarySettings:ApiKey` і `CloudinarySettings:ApiSecret`, для входу через Google `Google:ClientId`.

2. База даних (потрібен `dotnet tool install --global dotnet-ef`):

   ```powershell
   dotnet ef database update --project src/PaStudy.Infrastructure --startup-project src/PavStudy.API
   ```

3. API на `https://localhost:5000`, Swagger на `/swagger`:

   ```powershell
   dotnet run --project src/PavStudy.API --launch-profile https
   ```

4. Фронтенд на `http://localhost:4200`:

   ```powershell
   cd src/PaStudy.Web/PaStudy.office
   npm ci
   npm start
   ```

5. На порожній базі немає груп, а без групи студент не зареєструється. Групу й першого викладача створює [docs/first-run.sql](docs/first-run.sql), пояснення всередині.

## Документація

- [Правила навчання](docs/domain.md): ролі, курси, тести, як рахуються бали
- [Архітектура бекенду](docs/architecture.md) і [відхилення від неї](docs/architecture-deviations.md)
- [Дизайн](docs/design/README.md)
- [Рішення](docs/decisions/README.md): чому зроблено саме так
- [Тікети](https://github.com/ZhalobaPav/PaStudy/issues): що робимо

Автоматичне розгортання вимкнено: сайт переїжджає на інший хостинг. Старий процес лежить у `.github/workflows/deploy.yml`, у GitHub Actions він вимкнений.
