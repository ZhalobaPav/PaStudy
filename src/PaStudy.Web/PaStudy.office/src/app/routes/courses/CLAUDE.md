# courses

- Усі запити завдань, секцій, здач, квізів і файлів у `assignments/assignment.service.ts`, курсів і оцінок у `course.service.ts`.
- Створення секції та завдання повертає `BaseResponse`, дані лежать у `.data`.
- `submission/:id` це здача завдання, `submission/quiz/:id` це спроба квізу. Id з різних таблиць.
- Відповіді у квізі зберігаються одразу після вибору (`PATCH`), надсилання лише завершує спробу. Час рахується від `startedAt` із сервера.
- Конструктор квізу створює лише `SingleChoice` і `Matching`. Варіанти `SingleChoice` це прапорці, відповідь іде в `selectedOptionIds`.
- `quiz-store.service.ts` не використовується.
