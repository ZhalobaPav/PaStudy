# Core

## Where to look

- DTOs: `Helpers/DTOs/<feature>`. One file often holds several types, so search by type name, not by file.
- Exceptions: `Helpers/Exceptions`. Mappers: `Helpers/Extensions/MapperHelpers`. Roles and constants: `Helpers/StaticData/BaseConsts.cs`.

## Tasks and quizzes

- Submitting a task is a `TaskSubmission`, tied to `StudentId`. Taking a quiz is a `QuizAttempt`, tied to `UserId`.
- `QuizSubmission`, `QuestionAnswer` and `ScoringService` are the old quiz path, the frontend does not use it. The current one: `QuizAttemptService` and `QuizRepository`.
- In the submission list, `SubmissionListItemDto.Id` for a quiz is the attempt id, not a submission id.
- `SingleChoice` actually allows several answers: `SelectedOptionIds` is scored, not `SelectedOptionId`.
- The id of the right side of a match sent to the client is not the pair id (otherwise the answer would be visible). The database holds pair ids, `MatchingOptions` converts them. Return `CorrectMatches` and `IsCorrect` only to a teacher (`withAnswerKey`).
- `Reading` and `Laboratory` are in the enum but do not work: `ReadAssignment` is not in the EF model, `Laboratory` has no branch in the factory.
- A new assignment or question type needs changes in the factory, the EF configuration (discriminator), the mapper and the frontend.
