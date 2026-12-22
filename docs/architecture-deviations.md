# Реєстр відхилень від архітектури

Відхилення від правил з [architecture.md](architecture.md) станом на 2026-12-22. Усі записи мають статус **Відкрито**, доки не вказано інше.

Тут лише невідповідності патерну, а не всі баги проєкту. Де відхилення вже спричиняє помилку, це вказано окремо.

**Пріоритет:** **P1** означає, що відхилення вже створює дірки в доступі чи помилки або блокує інші виправлення. **P2** заважає розвитку й тестуванню. **P3** стосується порядку в коді.

Де саме в коді: `git grep -n "AD-05"`.

## Огляд

| ID | Відхилення | Правило | Пріоритет |
|---|---|---|---|
| [AD-01](#залежності) | Cloudinary у Core | 1, 8 | P2 |
| [AD-02](#залежності) | `IFormFile` у Core | 1 | P3 |
| [AD-03](#залежності) | `ClaimsPrincipal` у Core і репозиторіях | 6 | P2 |
| [AD-04](#залежності) | `EndpointGroupBase` в Infrastructure | 1 | P3 |
| [AD-05](#ендпоінти) | Ендпоінти оминають сервіс там, де є правила чи перевірка доступу | 2 | **P1** |
| [AD-06](#ендпоінти) | `IdentityService` без інтерфейсу | 2, 8 | P2 |
| [AD-07](#ендпоінти) | Бізнес-логіка в ендпоінтах | 2, 3 | P2 |
| [AD-08](#ендпоінти) | Сутності EF у відповідях API | 7 | P2 |
| [AD-09](#логіка-в-репозиторіях) | Спроби й оцінювання квізів у `QuizRepository` | 3, 4 | **P1** |
| [AD-10](#логіка-в-репозиторіях) | Оцінки й прогрес у `SubmissionRepository` | 3, 4 | **P1** |
| [AD-11](#логіка-в-репозиторіях) | Правила курсів у `CourseRepository` | 3, 4 | **P1** |
| [AD-12](#логіка-в-репозиторіях) | Правила запису на курс в `EnrollmentRepository` | 3, 4 | **P1** |
| [AD-13](#логіка-в-репозиторіях) | Доступ і файли в `AssignmentRepository` | 3, 4, 8 | P2 |
| [AD-14](#логіка-в-репозиторіях) | Правила в репозиторіях студентів, викладачів, нотифікацій | 3, 4 | P3 |
| [AD-15](#логіка-в-репозиторіях) | Репозиторії викликають інші репозиторії | 4 | P2 |
| [AD-16](#помилки) | Немає глобального обробника помилок | 5 | **P1** |
| [AD-17](#помилки) | `BaseResponse` замість винятків | 5 | P2 |
| [AD-18](#помилки) | Стандартні винятки .NET для помилок користувача | 5 | P2 |
| [AD-19](#помилки) | HTTP-коди в доменних винятках | 1, 5 | P3 |
| [AD-20](#розташування-та-дублювання) | Реалізація в папці інтерфейсів | 9 | P3 |
| [AD-21](#розташування-та-дублювання) | Сервіси не у своєму шарі | 4, 9 | P3 |
| [AD-22](#розташування-та-дублювання) | Дві реалізації оцінювання квізів | 3 | **P1** |
| [AD-23](#розташування-та-дублювання) | `NotificationService` залежить від репозиторіїв Core | 1 | P2 |

## Залежності

**AD-01. Cloudinary у Core.** `CloudinaryService` і пакет `CloudinaryDotNet` лежать у Core, а `IImageService` оголошено в тому ж файлі.
*Як має бути:* `IImageService` у `Core/Interfaces/Service`, клас і пакет в Infrastructure. Пакет `SixLabors.ImageSharp` у Core ніде не використовується, його можна прибрати.

**AD-02. `IFormFile` у Core.** Тип ASP.NET використовують `IFileService`, `FileService`, `IUploadFactory`, `UploadFactory`, `CreateAttachmentRequest` та `IAssignmentRepository.SaveFileAsync`.
*Як має бути:* ендпоінт передає `Stream`, назву файлу і тип вмісту. `CreateAttachmentRequest` ніде не використовується, його можна видалити.

**AD-03. `ClaimsPrincipal` у Core і репозиторіях.** Його приймають п'ять інтерфейсів репозиторіїв (`Assignment`, `Course`, `Enrollment`, `Submission`, `Teacher`), `IOverviewService` та `SubmissionMapping`.
*Як має бути:* параметр `string userId`.
*Помилка вже зараз:* `SubmissionMapping.MapToTaskDto` бере email з токена поточного користувача. Тому відповідь після оцінювання містить у полі студента email **викладача**.

**AD-04. `EndpointGroupBase` в Infrastructure.** Через цей базовий клас кожен файл ендпоінтів імпортує Infrastructure.
*Як має бути:* клас в API.

## Ендпоінти

**AD-05. Ендпоінти оминають сервіс там, де він потрібен.** Напряму в репозиторії ходять 24 підключені ендпоінти. Для 16 з них потрібен сервіс, бо там є правило або перевірка доступу:

| Група | Методи |
|---|---|
| `Assignment` | `GetAssignments`, `GetAssignmentById`, `StartAttemptAsync`, `SaveAnswer`, `SubmitAnswers`, `DeleteAssignment` |
| `Courses` | `GetStudentsGradebook`, `EnrollToCourse`, `CreateCourseAsync`, `BulkCreateCoursesAsync`, `UpdateCourse`, `BulkEnroll` |
| `Submission` | `GetSubmissionById`, `GetSubmissionsByAssignmentId`, `GetStudentAwnsers`, `GradeSubmissionTask` |

Решта 8 відповідають правилу 2 і відхиленням **не є**: `GetAllCategories`, `CreateCategory`, `GetGroups`, `GetNotifciationsAsync`, `GetCourses`, `GetCourseById`, `GetCategories`, `GetNotes`.

*Як має бути:* виклик через сервіс.
*Помилка вже зараз:* журнал оцінок курсу і список робіт до завдання віддаються будь-якому залогіненому користувачу, бо доступ не перевіряє ніхто.

**AD-06. `IdentityService` без інтерфейсу.** `Auth` залежить від конкретного класу з Infrastructure. Сам клас поєднує три справи: Identity і JWT, створення профілю студента чи викладача, керування транзакцією.
*Як має бути:* `IIdentityService` у Core. Створення профілю робить сервіс Core.

**AD-07. Бізнес-логіка в ендпоінтах.**

- `Auth.Register`: правило «публічна реєстрація створює лише студента». Додано разом з виправленням безпеки, місце цьому правилу в сервісі.
- `Auth.BulkRegister` і `Courses.BulkCreateCoursesAsync`: цикл і підрахунок результатів.
- `Notification.SendCourseInviteAsync` і `RespondToInviteAsync`: текст запрошення і сценарій «прийняти, потім зарахувати». Обидва методи не підключені до маршрутів.
- `Submission.GetStudentAwnsers`: перевірка ролі всередині методу.

**AD-08. Сутності EF у відповідях API.** `IAssignmentService` повертає `Assignment` і `Section`, `ICategoryRepository` повертає `Category`, і вони йдуть клієнту як є.
*Як має бути:* DTO. Інакше зміна таблиці змінює API, а навігаційні властивості можуть дати цикл у JSON.

## Логіка в репозиторіях

**AD-09. `QuizRepository`.** Старт спроби, перевірка часу, оцінювання відповідей і зміна статусу.
*Як має бути:* `QuizAttemptService` у Core. Оцінювання робить `IScoringService` (див. AD-22).

**AD-10. `SubmissionRepository`.** `GradeSubmissionAsync` перевіряє права і межі оцінки та створює нотифікацію. `UpdateCourseProgress` рахує прогрес і завершує курс. `GetSubmissionByIdAsync` перевіряє роль, але не те, чи викладач веде цей курс.
*Як має бути:* `SubmissionService` і окремий сервіс прогресу.

**AD-11. `CourseRepository`.** `CreateCourseAsync`, `UpdateCourseAsync` і `GetNotesAsync` вирішують, кому дозволена дія.
*Як має бути:* `CourseService` для створення й редагування. Для `GetNotesAsync` сервіс не потрібен: достатньо перенести перевірку ролі на маршрут.
*Помилка вже зараз:* якщо передати `TeacherId`, `CreateCourseAsync` не перевіряє, хто викликає, тому курс може створити і студент.

**AD-12. `EnrollmentRepository`.** `CreateEnrollmentAsync` і `BulkEnrollStudentsByEmailsAsync` містять правила зарахування і тексти для користувача.
*Як має бути:* `EnrollmentService`.
*Помилка вже зараз:* масове зарахування не перевіряє, чи веде користувач цей курс.

**AD-13. `AssignmentRepository`.** `GetSectionsAsync` і `DeleteAssignmentAsync` перевіряють доступ, `AddAttachmentsToAssignment` створює вкладення через фабрику, `SaveFileAsync` пише файл на диск.
*Як має бути:* доступ перевіряє `AssignmentService`. `SaveFileAsync`, `AddAttachmentsToAssignment`, `GetQuizForPassingAsync` і `GetAssignmentsAsync` ніхто не викликає, їх можна видалити.

**AD-14. Репозиторії студентів, викладачів, нотифікацій.** `CreateStudentAsync` і `CreateTeacherAsync` перевіряють унікальність профілю, `CanUserManageCourse` та `IsTeacher` перевіряють роль, `RespondToInvitationAsync` вирішує, чи можна відповісти на запрошення.
*Як має бути:* перевірки в сервісах. `IsTeacher` ніхто не викликає.

**AD-15. Репозиторії викликають інші репозиторії.**

| Репозиторій | Залежить від |
|---|---|
| `AssignmentRepository` | `ITeacherRepository`, `IStudentRepository` (не використовується) |
| `CourseRepository` | `ITeacherRepository` |
| `QuizRepository` | `ISubmissionRepository`, `IStudentRepository` |
| `SubmissionRepository` | `ITeacherRepository`, `INotificationRepository` |

*Як має бути:* їх поєднує сервіс. Зникне разом з AD-09 – AD-13.

## Помилки

**AD-16. Немає глобального обробника помилок.** Частина ендпоінтів ловить винятки сама і по-різному, решта не ловить зовсім, тож `ForbiddenException` там стає 500. `try/catch` є в `Category`, `Courses`, `Notification`, `Overview` і `Submission`.
*Як має бути:* `IExceptionHandler` + `AddProblemDetails()`, а `try/catch` з ендпоінтів прибрати.
*Помилка вже зараз:* `Category` і `Submission` передають у відповідь сам об'єкт винятку, а `Overview` віддає stack trace.

**AD-17. `BaseResponse` замість винятків.** `AssignmentService` повертає `Failure`, і клієнт отримує HTTP 200 з `succeeded: false`. Так само поводиться `Auth.Login` з `AuthResultDto`: неправильний пароль дає 200.
*Як має бути:* доменні винятки.
*Увага:* `login.component.ts` у фронтенді читає `succeeded`, тож міняти треба разом.

**AD-18. Стандартні винятки .NET.** `ArgumentException`, `KeyNotFoundException`, `InvalidOperationException`, `UnauthorizedAccessException` і просто `Exception` замість доменних. У Core, Infrastructure та API таких `throw` 44 разом з `ArgumentNullException` і `NotSupportedException`, частина з яких доречна.
Міток у коді **немає**, бо їх було б забагато. Знайти:

```powershell
git grep -nE "throw new (Exception|UnauthorizedAccess|KeyNotFound|InvalidOperation|Argument|NotSupported)" -- "*.cs"
```

**AD-19. HTTP-коди в доменних винятках.** `ForbiddenException` і `NotEnrolledException` мають властивість `StatusCode`.
*Як має бути:* код визначає обробник в API.

## Розташування та дублювання

**AD-20. Реалізація в папці інтерфейсів.** `QuizSubmissionService` лежить у `Core/Interfaces/Service`.
*Як має бути:* `Core/Services`.

**AD-21. Сервіси не у своєму шарі.** `OverviewService` лише поєднує репозиторії, тож його місце в Core. `AttachmentService` працює з `DbContext` напряму. Його метод ніхто не викликає, хоча сам сервіс інжектується в `AssignmentService`, тому його можна видалити.

**AD-22. Дві реалізації оцінювання квізів.** `ScoringService` і `QuizRepository.SubmitAttemptAsync` рахують бали по-різному. Для питання з кількома відповідями перший дивиться на один варіант, другий порівнює весь набір.
*Як має бути:* одна реалізація в `ScoringService` за правилами з `QuizRepository`, бо саме ними користуються спроби квізів.

**AD-23. `NotificationService` залежить від репозиторіїв Core.** `NotificationHub` і `SubmissionGradedConsumer` інжектують репозиторії, але проєкт не посилається на Infrastructure, тож реалізацій у нього немає.
*Як має бути:* отримує все потрібне в повідомленні з Contracts.
*Помилка вже зараз:* проєкт не компілюється.

## Порядок виправлення

1. **AD-16.** Обробник помилок. Без нього доменні винятки з нових сервісів стануть 500.
2. **AD-12, AD-11, AD-10** разом з їхньою частиною AD-05. Тут закриваються дірки в доступі.
3. **Рішення про транзакції**, далі **AD-09 і AD-22**. Рішення потрібне і для перенесення оцінювання з AD-10.
4. **AD-17 і AD-08** разом з правками фронтенду.
5. Решта, коли правимо відповідний файл.
