# Learning rules

How the platform works now, as its users see it. Where a rule lives in the code is stated at the end of each section. How the code is built is described in [architecture.md](architecture.md).

## Roles

- A **student** appears after open registration. It is not possible to choose another role when registering.
- A **teacher** is created only by another teacher through `POST /api/Auth/bulk-register`.
- There is no administrator.
- A student always belongs to a group. Groups are added only directly in the database, there is no screen for them.
- A teacher may or may not be the curator of a group.
- Email, phone and date of birth in the user list are visible only to teachers.

Code: `Endpoints/Auth.cs`, `UserService`.

## Course

- A teacher creates a course. A course has a category and may have several teachers.
- Only someone who teaches the course can manage it. The "Teacher" role alone is not enough.
- A student enrols themselves, without confirmation. A teacher of the course can enrol students in bulk by email.
- Only members see the assignments: enrolled students and teachers of the course.
- Course invitations are written but not connected: they have no routes.

Code: `CourseAccessService` (the only place that checks access), `CourseService`, `EnrollmentService`.

## Assignment

A course consists of sections, a section of assignments. Two types work:

| Type | Who grades |
|---|---|
| Task (`Task`) | The teacher by hand, from 0 to the maximum points |
| Quiz (`Quiz`) | The system, right after completion |

- The due date only informs: the server does not forbid submitting later.
- A grade can be changed. The student gets a notification after every grading. Only the recipient sees it, and opening it marks it as read.
- A deleted assignment stays in the database marked `IsDeleted`.

Code: `SubmissionService`, `SubmissionRepository.GradeSubmissionAsync`, `AssignmentFactory`.

## Quiz

- Time runs from the moment of the start. An unfinished attempt continues rather than starting over. A student has at most one unfinished attempt per quiz.
- Answers are saved on the server one by one. New ones are not accepted after time runs out.
- The frontend itself finishes the quiz when time is up or the student leaves the tab for the third time.
- The number of attempts is unlimited.

Points per question:

| Question | Rule |
|---|---|
| With options | Full points only for an exact match: all correct options chosen and no extra one |
| Matching | A share of the points for each correct pair: 1 of 3 gives a third |

The quiz score is the sum of the points for the questions. The teacher enters the maximum points of the quiz separately, and the system does not check them against the sum.

Code: `QuizRepository.SubmitAttemptAsync`, `quiz-attempt.component.ts`. `ScoringService` is the old path and does not affect the grade.

## Progress and final grade

- **Progress** = (graded tasks + completed quizzes) / all assignments of the course.
- **Final grade** = sum of the points for tasks + the best attempt of each quiz. It is a sum, not a percentage.
- At 100% progress the enrolment becomes completed.
- Both numbers are stored in the enrolment. They are recalculated after a submission is graded and after a quiz is completed, not after an assignment is added or deleted.

Code: `SubmissionRepository.UpdateCourseProgress`.

## Not decided yet

Behaviour in these cases came about by itself, nobody approved it. Do not treat it as a rule, ask first.

- Whether one task can be submitted several times, and which submission counts then.
- How many attempts a quiz should have.
- What to do with an attempt when time is up and the student has not finished it.
- Whether to accept work after the due date.
- Whether the maximum points of a quiz must equal the sum of the points for its questions.
