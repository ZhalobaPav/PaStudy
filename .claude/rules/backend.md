---
paths:
  - "src/PavStudy.API/**"
  - "src/PaStudy.Core/**"
  - "src/PaStudy.Infrastructure/**"
  - "src/PaStudy.Contracts/**"
  - "src/PaStudy.NotificationService/**"
---

# Бекенд

Повні правила з поясненнями: `docs/architecture.md`. Прочитай його перед новим сервісом, репозиторієм або групою ендпоінтів.

## Команди (з кореня репозиторію)

```powershell
dotnet build src/PavStudy.API/PavStudy.API.csproj
dotnet run --project src/PavStudy.API --launch-profile https
dotnet ef migrations add <Name> --project src/PaStudy.Infrastructure --startup-project src/PavStudy.API
```

## Шари

- Core не залежить від EF Core, ASP.NET, Cloudinary. Лише від Contracts.
- API звертається до Infrastructure тільки в `Program.cs`.
- Інтерфейси в `Core/Interfaces`, сервіси в `Core/Services`, репозиторії та зовнішні системи в Infrastructure.

## Ендпоінт

- Minimal API, клас-нащадок `EndpointGroupBase`. Викликає один метод і повертає результат, без `try/catch` і бізнес-умов.
- Група за замовчуванням має `RequireAuthorization()`. Анонімний доступ дозволяй явно й лише де треба. Роль перевіряй через `RequireRole` на маршруті.
- **Сервіс** потрібен, якщо є перевірка доступу до конкретного курсу чи роботи, бізнес-правило або кілька репозиторіїв. Просте читання чи запис може йти **напряму в репозиторій**.
- Далі API передавай `string userId`, а не `ClaimsPrincipal`.

## Сервіс і репозиторій

- Бізнес-правила і перевірки доступу лише в сервісах. Кожне правило має одну реалізацію. Доступ до курсу перевіряє `ICourseAccessService`.
- Репозиторій лише читає і пише: не перевіряє права, не викликає інші репозиторії.
- Для читання проєктуй у DTO через `Select` і додавай `AsNoTracking()`. Пагінація завжди з `OrderBy`.
- Не запускай паралельні запити на одному `DbContext`.
- Назовні повертай DTO, не сутності.
- Асинхронні методи: суфікс `Async`, `CancellationToken` останнім параметром, і передавай його далі.

## Помилки

- Кидай нащадків `DomainException`: `NotFoundException`, `ForbiddenException`, `BadRequestException`. Не `BaseResponse.Failure` і не `Exception`.
- На HTTP-код їх перетворює `GlobalExceptionHandler` в API. Стандартні винятки .NET він віддає як 500.
- Клієнту не віддавай stack trace і об'єкт винятку.
- Масова операція не падає на першій помилці, а повертає підсумок: що вдалося і що ні, з причиною.

## Міграції

Застосовану міграцію не редагуй, створюй нову. Перевір згенерований код на втрату даних.

## Відхилення

Коментар `// ARCH-DEVIATION AD-XX` позначає код, який порушує архітектуру. Не бери його за зразок. Виправив: видали мітку й онови статус у `docs/architecture-deviations.md`.
