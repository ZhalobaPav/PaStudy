# shared

- **Таблиця** `app-table`: колонки задає `TableConfig`, рядок задає `rowTemplate`. Кількість і порядок клітинок у шаблоні мають збігатися з `headers`, інакше рядок зсунеться. `name` заголовка з фільтром це ім'я параметра запиту.
- Таблиця сама робить перший запит. Посторінкове завантаження не працює: таблиця надсилає `take`/`skip`, бекенд курсів і робіт чекає `pageNumber`/`pageSize`, а `emitFetch(true)` ніхто не викликає. Тому видно лише перші 10 записів.
- **Модальне вікно**: наслідуй `BaseModalComponent`, відкривай через `ModalService.open`, результат приходить у `.closed`.
- **Редактор** `app-text-editor` вставляє картинку з тимчасовим `blob:` URL. Перед збереженням завантаж файли й заміни URL. Зразок: `onSubmit` у `create-assignment-modal`.
- `QuestionType` лежить у `components/table/models/table.models.ts`.
