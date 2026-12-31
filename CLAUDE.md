# PaStudy

Навчальна платформа: Angular 17 + ASP.NET Core (.NET 10) + MSSQL.

## Де що лежить

- `src/PavStudy.API`, `src/PaStudy.Core`, `src/PaStudy.Infrastructure`, `src/PaStudy.Contracts`, `src/PaStudy.NotificationService`: бекенд. Правила в `.claude/rules/backend.md`.
- `src/PaStudy.Web/PaStudy.office`: фронтенд. Правила в `CLAUDE.md` у цій папці.
- `docs/architecture.md`: затверджена архітектура бекенду.
- `docs/architecture-deviations.md`: де код поки від неї відходить.
- `docs/domain.md`: ролі, доступ, тести, бали й прогрес. Прочитай перед зміною цих правил і онови разом із кодом.
- `docs/decisions/`: чому вибрано саме так. Перед пропозицією змінити підхід глянь перелік у `README.md` там.
- `docs/design/`: макети сторінок, правила в `README.md` там.
- Робота ведеться в GitHub Issues (`gh issue list`). Номер тікета вказуй у коміті.

## Правила важливіші за наявний код

Частина коду написана до появи цих правил і їм суперечить. Новий код пиши за правилами, навіть якщо сусідній файл зроблено інакше. Не копіюй старий підхід «для однаковості».

Старий код підтягуй поступово: виправляй те, що й так змінюєш, якщо це не роздуває зміну. Великий рефакторинг спершу запропонуй.

## Спільне

- Доступ і бізнес-правила перевіряє бекенд. Перевірка на фронтенді лише для зручності користувача.
- Зміна DTO або маршруту зачіпає обидві сторони: онови й модель у фронтенді.
- Тексти для користувача українською, назви в коді англійською.
- Секрети не потрапляють у репозиторій: ні в `appsettings*.json`, ні в `environment.*.ts`.
- Нові залежності (NuGet, npm) спершу погоджуй.

## Економія токенів

- Не читай: `package-lock.json`, `Migrations/*.Designer.cs`, `PaStudyDbContextModelSnapshot.cs`. Схему бази видно з `Data/Configurations` і сутностей.
- `docs/architecture-deviations.md` великий: шукай потрібне через `git grep "AD-XX"`.
- Папка API зветься `PavStudy.API` (з «v»), решта `PaStudy.*`.
- У назвах є одруки, шукай саме так: `Awnser`, `Reponses`, `contsants`, `intereceptor`, `Extenstions`, `Feadback`.
- Збирай лише проєкт API, а не рішення: `NotificationService` не компілюється.
- Тестів бекенду немає. Перевірка: збірка і запит до запущеного API.
- Розгортання на Google вимкнено в GitHub Actions (workflow `Deploy`), сайт переїжджає на інший хостинг. Не вмикай без прохання.
