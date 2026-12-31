# shared

- **Table** `app-table`: `TableConfig` defines the columns, `rowTemplate` defines the row. The number and order of cells in the template must match `headers`, otherwise the row shifts. The `name` of a header with a filter is the query parameter name.
- The table makes the first request itself and sends `pageNumber`/`pageSize`. The «Показати ще» ("show more") button appears only with `[paged]="true"`. Enable it only where the backend supports pages: `/Users` and the gradebook return everything at once.
- **Modal**: extend `BaseModalComponent`, open it through `ModalService.open`, the result arrives in `.closed`.
- **Editor** `app-text-editor` inserts an image with a temporary `blob:` URL. Upload the files and replace the URLs before saving. Example: `onSubmit` in `create-assignment-modal`.
- `QuestionType` is in `components/table/models/table.models.ts`.
