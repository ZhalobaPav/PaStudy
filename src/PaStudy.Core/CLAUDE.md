# Core

## Де шукати

- DTO: `Helpers/DTOs/<фіча>`. В одному файлі часто кілька типів, тому шукай за іменем типу, а не файлу.
- Винятки: `Helpers/Exceptions`. Мапери: `Helpers/Extensions/MapperHelpers`. Ролі й константи: `Helpers/StaticData/BaseConsts.cs`.

## Завдання і квізи

- Здача завдання це `TaskSubmission`, прив'язана до `StudentId`. Проходження квізу це `QuizAttempt`, прив'язане до `UserId`.
- `QuizSubmission`, `QuestionAnswer` і `ScoringService` це старий шлях квізів, фронтенд ним не користується. Чинний: `QuizAttemptService` і `QuizRepository`.
- У списку робіт `SubmissionListItemDto.Id` для квізу це id спроби, а не здачі.
- `SingleChoice` насправді дозволяє кілька відповідей: оцінюється `SelectedOptionIds`, а не `SelectedOptionId`.
- Id правої частини відповідності для клієнта це не id пари (інакше видно відповідь). У базі лежать id пар, перетворює `MatchingOptions`. `CorrectMatches` та `IsCorrect` віддавай лише викладачу (`withAnswerKey`).
- `Reading` і `Laboratory` є в enum, але не працюють: `ReadAssignment` немає в моделі EF, для `Laboratory` немає гілки у фабриці.
- Новий тип завдання чи питання потребує змін у фабриці, конфігурації EF (дискримінатор), мапері й фронтенді.
