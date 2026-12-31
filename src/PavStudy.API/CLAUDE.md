# API

- Маршрут групи це ім'я класу: `/api/{ClassName}`. Перейменування класу ламає фронтенд. Групи реєструються самі, у `Program.cs` нічого не додавай.
- Порядок аргументів свій: `MapGet(handler, "шаблон")`. Ім'я методу-обробника стає іменем маршруту, тому має бути унікальним у **всіх** групах.
- `Endpoints/Group.cs` містить клас `Groups`. `Endpoints/Students.cs` порожній, студенти в `Users`.
- Локально: `https://localhost:5000`, Swagger на `/swagger`. Міграції при старті застосовуються лише з `RUN_MIGRATIONS=true`.
- Локальні секрети клади в `dotnet user-secrets`, на сервері це змінні з `src/docker-compose.yml`.
- Журнал `Logs/pastudy-log-*.txt` містить лише помилки.
