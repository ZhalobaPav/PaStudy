# Infrastructure

- Усі сервіси, репозиторії та фабрики, також із Core, реєструй у `ConfigureDependencies/DependencyInjection.cs`.
- У `PaStudyDbContext` немає `DbSet`: бери `_context.Set<T>()`. Нова сутність потрапляє в модель через клас у `Data/Configurations`.
- `Created` і `LastModified` заповнює інтерцептор. `CreatedBy` і `LastModifiedBy` він не заповнює, став вручну.
- `Assignment` видаляється м'яко (`IsDeleted`) і має глобальний фільтр запитів.
- Ієрархії (`Assignment`, `Submission`, `Question`, `Attachment`) лежать в одній таблиці з рядковим дискримінатором.
- `DataSeederService` ніхто не викликає, а його записи не мають облікових записів, тож увійти під ними не можна.
- `AddMessageBroker` не підключено: API нічого не публікує в RabbitMQ.
- `UserRepository.cs` порожній. Користувачі: `UserService` у Core, вхід і реєстрація: `IdentityService`.
- Великі файли: `AssignmentRepository`, `QuizRepository`, `SubmissionRepository`. Знайди метод через grep і читай лише його.
