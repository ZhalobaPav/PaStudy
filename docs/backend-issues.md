# Backend issue register

Result of the backend review of 2026-12-31: database access, races, errors and configuration. Every entry is **Open** unless stated otherwise. When one is fixed, update its status here.

Departures from the approved architecture are in [architecture-deviations.md](architecture-deviations.md) and are not repeated here, only linked as `AD-XX`.

**Priority:** **P1** a user loses data, sees a wrong result or gets an error, or the cost grows with every user of the platform. **P2** gets in the way as data grows, or hinders development. **P3** tidiness.

**Checked:** *app* means reproduced in the running API, *measured* means measured on the test database, *code* means found by reading only.

## How it was measured

A temporary database with 5,000 students, 2,000 courses, 50,000 quiz attempts, 100,000 notifications and one course with 1,000 students and about 150 assignments. "Reads" are 8 KB pages SQL Server reads from memory for one request. They depend on the data, not on the speed of the computer, so compare them rather than milliseconds.

| Request | Queries | Reads | Time in SQL |
|---|---|---|---|
| Grade a submission | 9 | 159,783 | 280 ms |
| Finish a quiz of 40 questions | 8 | 161,468 | 686 ms |
| Course page (sections) | 1 | 9,928 | 62 ms |
| Grades of a student (notes) | 1 | 1,475 | 123 ms |
| Notifications in the header | 1 | 1,827 | 98 ms |
| Open a quiz | 5 | 1,250 | 99 ms |
| User list | 2 | 312 | 96 ms, response 1.6 MB |
| Bulk registration of 50 users | 650 | 3,079 | 83 ms, request 2.8 s |

After the first group of fixes, on the same data:

| Request | Queries | Reads | Time in SQL |
|---|---|---|---|
| Grade a submission | 9 | 124 | 3 ms |
| Finish a quiz of 40 questions | 12 | 840 | 8 ms |
| Course page (sections) | 1 | 1,258 | 4 ms, response 11 kB instead of 352 kB |
| Grades of a student (notes) | 1 | 214 | 1 ms |
| Notifications in the header | 1 | 6 | 0 ms |
| Open a quiz | 5 | 29 | 1 ms |
| User list | 2 | 266 | 106 ms, response 6 kB instead of 1.6 MB |
| Bulk creation of 50 courses | 5 instead of 150 | 741 | 6 ms |
| Bulk creation of 50 sections | 5 instead of 102 | 309 | 2 ms |

The descriptions below keep the original state, so that the reason for each fix stays clear.

## Overview

| ID | Problem | Priority | Checked |
|---|---|---|---|
| BE-01 | Quiz attempts are searched without an index | Fixed | measured |
| BE-02 | Notifications are searched without an index | Fixed | measured |
| BE-03 | Finishing a quiz multiplies rows: 8,000 instead of 280 | Fixed | measured |
| BE-04 | N+1: a query per item in bulk registration (courses and sections are fixed) | P2 | measured |
| BE-05 | The gradebook returns everybody (the user list is fixed) | P2 | measured |
| BE-06 | The course page loads everything at once | Fixed | measured |
| BE-07 | Progress is recalculated from scratch, 9 queries per grade | P2 | measured |
| BE-08 | Saving one answer loads all answers | Fixed | measured |
| BE-09 | Entities are loaded with tracking only to be read (starting a quiz is fixed) | P2 | code |
| BE-10 | Page size has no limits, page 0 gives 500 | Fixed | app |
| BE-11 | Search cannot use an index | Fixed | code |
| BE-12 | Reference data is read from the database every time | P3 | code |
| BE-13 | Responses are not compressed | Fixed | app |
| BE-14 | Two simultaneous starts create two quiz attempts | Fixed | app |
| BE-15 | Simultaneous saves create two answers to one question | Fixed | app |
| BE-16 | Answers are lost when time runs out | **P1** | app |
| BE-17 | Submitting a task again gives 500 | **P1** | app |
| BE-18 | Simultaneous enrolment gives 500 | P2 | app |
| BE-19 | Sections get the same order number | P2 | app |
| BE-20 | One action is saved in several steps without a transaction | P2 | code |
| BE-21 | A student never sees personal notifications | Fixed | app |
| BE-22 | A finished quiz looks not started on the course page | Fixed | app |
| BE-23 | Search by full name finds nobody | Fixed | app |
| BE-24 | A missing course gives 200 and `null` | Fixed | app |
| BE-25 | Uniqueness of a profile is checked only in code | P2 | code |
| BE-26 | Requests do not stop when the user leaves | P2 | code |
| BE-27 | Every SQL query is written to the log | Fixed | app |
| BE-28 | No retry when the database connection breaks | P2 | code |
| BE-29 | The allowed frontend address is fixed in the code | P2 | code |
| BE-30 | EF Core model warnings at startup | P3 | app |
| BE-31 | Failed migrations do not stop the application | P2 | code |

## Database access

**BE-01. Quiz attempts without an index.** Attempts are always searched by `UserId`, but it is `nvarchar(max)`, and SQL Server cannot index such a column. The database reads the whole table, and for progress recalculation it does so several times over. The more attempts all students have made, the slower every grade.
*Solution:* limit `UserId` to 450 characters, as in `AspNetUsers`, and add an index on (`UserId`, `QuizId`) that includes `Status`, `TotalScore` and `SubmittedAt`. The teacher's list of quiz submissions needs a separate look: this index does not help it.

**BE-02. Notifications without an index.** The header requests notifications where `RecipientUserId IS NULL`, while the existing index covers only `IS NOT NULL`. When there are few general notifications, the whole table is read.
*Solution:* an index for general notifications. Do it together with BE-21, which changes the query itself.

**BE-03. Row multiplication when finishing a quiz.** `SubmitAttemptAsync` joins answers, questions and options in one query, so the database returns every combination: 40 answers × 40 questions × 5 options = 8,000 rows instead of 280. A quiz twice as long costs four times more. EF Core warns about this in the log.
*Solution:* `AsSplitQuery()`, as already done in `GetQuizAttemptDetailsAsync`. The same applies to the new attempt in `StartAttemptAsync` and to `QuestionRepository`.

**BE-04. N+1 in bulk operations.** Items are processed one by one, each with its own queries and `SaveChanges`:

| Operation, 50 items | Queries |
|---|---|
| `BulkRegister` | 650 (13 per user) |
| `BulkCreateAsync` for courses | 150 (3 per course, the teacher is read again each time) |
| `BulkCreateSectionsAsync` | 102 (2 per section) |

*Solution:* read what is shared once, add everything with `AddRange` and save once. For registration, check roles and groups once before the loop; users themselves are still created one at a time through `UserManager`, and password hashing also takes a noticeable part of the time. Bulk enrolment already works properly and can serve as a model.

**BE-05. The user list returns everybody.** `GetStudents` and `GetTeachers` have neither paging nor sorting: 5,000 users make a 1.6 MB response. `UserFilter` has `Take` and `Skip`, but nobody uses them.
*Solution:* paging with `OrderBy` on the server and in the frontend table. The gradebook has the same problem, 226 kB for 1,000 students: it is still open, because the frontend searches in the loaded rows.

**BE-06. The course page loads everything at once.** `GetSectionsAsync` returns full descriptions of all assignments with attachments, 352 kB for 150 assignments, although the list shows only titles. The submission status is found by the same subquery written three times.
*Solution:* a short DTO for the list without the description and attachments, one subquery for the status. Do it together with BE-22.

**BE-07. Progress from scratch.** After every grade `UpdateCourseProgress` reads the enrolment, the student, the number of assignments, all grades and all attempts one after another. `Update(enrollment)` then rewrites every column, although only three change.
*Solution:* compute it with one or two queries and remove the `Update` call. The rule itself moves to a service (AD-10).

**BE-08. Saving one answer.** Each click in a quiz loads the attempt, the quiz with its description and all saved answers in order to change one. It is cheap now (10 reads), but it happens on every click.
*Solution:* read only the attempt status, start time and time limit, and the single answer needed.

**BE-09. Tracking for reads.** `StartAttemptAsync` loads the attempt with all questions as tracked entities just to build a response. `GetByUserIdAsync` for students and teachers is mostly used only to get the `Id`.
*Solution:* a `Select` projection or `AsNoTracking()`, as the backend rules require.

**BE-10. Page size.** `pageNumber=0` gives 500, and `pageSize=100000` is accepted. The profile page itself requests `int.MaxValue` courses.
*Solution:* validate in `BaseFilterRequest`: the page starts from 1, the size has an upper limit, a violation gives 400.

**BE-11. Search.** `ToLower().Contains()` and `LIKE '%text%'` read the whole table. `ToLower` is also not needed if the column collation ignores case, as it does on SQL Server by default. Not noticeable with thousands of rows.
*Solution:* remove `ToLower`. Consider full-text search only if the volume grows.

**BE-12. Reference data.** Categories and groups almost never change but are read on every request.
*Solution:* a short in-memory cache that is cleared when a category is added.

**BE-13. No compression.** The API returns JSON without gzip even when the browser asks for it. Repetitive JSON such as the user list compresses well.
*Solution:* `AddResponseCompression` or compression in the reverse proxy on the new hosting.

## Races and data integrity

**BE-14. Two quiz attempts.** Six simultaneous starts created six different attempts. An ordinary double click or two tabs is enough. Answers are then divided between attempts.
*Solution:* a unique index on (`UserId`, `QuizId`) filtered by the `InProgress` status. On a conflict return the attempt that already exists.

**BE-15. Two answers to one question.** Four simultaneous saves of the first answer to a question created two rows. Scoring takes whichever comes first, so the student's latest choice may be ignored.
*Solution:* a unique index on (`QuizAttemptId`, `QuestionId`) instead of the current one, and an update on a conflict.

**BE-16. Answers are lost when time runs out.** If an answer arrives after the end of the quiz, the attempt becomes `Expired`. After that it cannot be finished: 400, no score, although the earlier answers were saved in time.
*Solution:* needs a decision from the project owner, the question is listed in [domain.md](domain.md). Suggested: score automatically what was saved before the end.

**BE-17. Submitting a task again.** The second submission violates the unique index on (`AssignmentId`, `StudentId`), and the student sees a server error. A double click does the same. A `Rejected` status exists, but a rejected task cannot be submitted again either.
*Solution:* first decide whether resubmission is allowed ([domain.md](domain.md)). Then either update the submission or return a clear 400.

**BE-18. Enrolment.** Out of four simultaneous requests one succeeds and three give 500. The data stays correct.
*Solution:* treat a primary key violation as "already enrolled".

**BE-19. Section order.** `CreateSectionAsync` takes `MAX(Order) + 1` in a separate query. Six simultaneous requests all got number 1, so the order of sections is random.
*Solution:* a unique index on (`CourseId`, `Order`) and a retry, or calculate the number in the same transaction.

**BE-20. No transaction.** Grading saves the grade, then progress, then the notification, each separately. Finishing a quiz saves the attempt, then progress. If something fails halfway, the grade exists but progress is old, and nothing recalculates it.
*Solution:* one `SaveChanges` per action. This becomes simple once AD-10 and AD-15 are fixed.

**BE-25. One profile per user.** `CreateStudentAsync` and `CreateTeacherAsync` check for an existing profile with a query, but the indexes on `UserId` are not unique.
*Solution:* make them unique. Check the data for duplicates before the migration.

## Wrong results

**BE-21. Personal notifications.** `GetNotifications` returns only notifications without a recipient. After grading a notification is created for the student, but the student receives an empty list.
*Solution:* return the user's own notifications together with the general ones, and add marking as read.

**BE-22. Quiz status on the course page.** The status is taken only from `Submission`, while a quiz is stored in `QuizAttempt`. A finished quiz always looks not started. `Graded` is never returned either.
*Solution:* take the status of a quiz from completed attempts.

**BE-23. Search by full name.** Each word field is compared with the whole search text, so "Шевченко" finds the student and "Шевченко Марія" does not.
*Solution:* split the text into words and require each to match one of the fields.

**BE-24. A missing course.** `GET /api/Courses/{id}` returns 200 with `null` instead of 404.
*Solution:* `NotFoundException`, as for assignments.

## Operation

**BE-26. Requests do not stop.** `CancellationToken` does not reach the database in most methods of `QuizRepository`, in grading, progress recalculation and file upload. When a user closes the page, the server finishes the work anyway.
*Solution:* pass the token on in reads. Do not cancel an action halfway until BE-20 is fixed.

**BE-27. The log.** The level for SQL commands is `Information` in the main settings, so every query is printed in production too.
*Solution:* `Warning` by default and `Information` only in `appsettings.Development.json`.

**BE-28. Connection failures.** A short network break or a database restart goes straight to the user as 500.
*Solution:* `EnableRetryOnFailure()`. Registration opens a transaction manually and has to be wrapped in an execution strategy, otherwise it stops working.

**BE-29. Frontend address.** CORS allows only `http://localhost:4200`, written in `Program.cs`. If the site and the API are on different addresses after the move, the browser will block every request.
*Solution:* take the list of addresses from the configuration.

**BE-30. Model warnings.** Deleted assignments are hidden by a filter, but their submissions and attempts are not. Answers stored as JSON have no value comparer. `FinalGrade` has no precision set.
*Solution:* matching filters or optional relations, a `ValueComparer`, `HasPrecision`.

**BE-31. Failed migrations.** `ApplyDockerMigrations` writes the error to the log and starts the application with an old schema. Errors then appear in random places.
*Solution:* stop the startup if migrations were requested and failed.

## Order of fixing

1. **After a decision:** BE-16, BE-17, with tests.
2. **Together with moving logic to services (AD-09, AD-10):** BE-07, BE-20, BE-09, BE-26.
3. **Before the move to the new hosting:** BE-28, BE-29, BE-31.
4. **Lists and bulk operations:** the gradebook in BE-05, registration in BE-04.
5. The rest when the file is being edited: BE-12, BE-18, BE-19, BE-25, BE-30.
