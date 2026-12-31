# NotificationService

Проєкт недописаний: не компілюється, не розгортається, повідомлень від API не отримує. Не лагодь його побіжно під час іншої задачі. Що не так, описано в `docs/architecture-deviations.md`, AD-23.

Для роботи потрібен кореневий `docker-compose.yml`: RabbitMQ (`5672`) і MailHog (`1025`, листи на `http://localhost:8025`). `src/docker-compose.yml` це інше: сам застосунок.
