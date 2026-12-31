# courses

- All requests for assignments, sections, submissions, quizzes and files are in `assignments/assignment.service.ts`, those for courses and grades in `course.service.ts`.
- Creating a section or an assignment returns a `BaseResponse`, the data is in `.data`.
- `submission/:id` is a task submission, `submission/quiz/:id` is a quiz attempt. The ids come from different tables.
- Quiz answers are saved right after being chosen (`PATCH`), submitting only finishes the attempt. Time is counted from the server's `startedAt`.
- The quiz builder creates only `SingleChoice` and `Matching`. `SingleChoice` options are checkboxes, the answer goes into `selectedOptionIds`.
- `quiz-store.service.ts` is not used.
