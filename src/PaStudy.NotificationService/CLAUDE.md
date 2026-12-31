# NotificationService

The project is unfinished: it does not compile, is not deployed and gets no messages from the API. Do not repair it in passing during another task. What is wrong is described in `docs/architecture-deviations.md`, AD-23.

It needs the root `docker-compose.yml`: RabbitMQ (`5672`) and MailHog (`1025`, mail at `http://localhost:8025`). `src/docker-compose.yml` is something else: the app itself.
