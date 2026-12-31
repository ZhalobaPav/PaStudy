# Frontend issue register

Result of the frontend review of 2026-12-31. Every entry is **Open** unless stated otherwise. When one is fixed, update its status here.

**Priority:** **P1** a user loses data, sees a wrong result or gets stuck, or everyone pays for it on each visit. **P2** gets in the way of users or development. **P3** tidiness.

**Checked:** *app* means reproduced in the running application, *build* means measured in the production build, *code* means found by reading only.

## Overview

| ID | Problem | Priority | Checked |
|---|---|---|---|
| FE-01 | The first page after sign-in downloads the code of all course pages | Fixed | build |
| FE-02 | The whole Swiper library for one list of courses | Fixed | build |
| FE-03 | The full Angular Material theme for one menu | P2 | build |
| FE-04 | Sign-in and registration pages are in the initial bundle | P2 | build |
| FE-05 | The animation engine is downloaded although animations are off | P2 | build |
| FE-06 | The text editor is loaded where nobody edits | P2 | build |
| FE-07 | No page for an unknown address | Fixed | app |
| FE-08 | Lazy loading of assignments does not work, their routes are registered twice | P2 | app |
| FE-09 | Tabs are not in the address | P2 | app |
| FE-10 | The requested address is lost on sign-in | P2 | app |
| FE-11 | Sign-in has two addresses and opens for a signed-in user | P3 | app |
| FE-12 | No role check on routes, the users page is not in the menu | P2 | app |
| FE-13 | After deleting an assignment the user leaves the course | Fixed | app |
| FE-14 | The "Кабінет" link reloads the application | Fixed | code |
| FE-15 | Request errors disappear | **P1** | app |
| FE-16 | A changed course category is not saved, but success is shown | Fixed | app |
| FE-17 | A dialog gets stuck after an error | Fixed | app |
| FE-18 | The quiz timer sends the attempt every second and starts from 00:00 | **P1** | app |
| FE-19 | A failed quiz submission looks like a successful one | **P1** | code |
| FE-20 | Search does nothing in the participants list and the gradebook | Fixed | app |
| FE-21 | The global loader removes page content | P2 | code |
| FE-22 | The role stays in memory after sign-out | P2 | code |
| FE-23 | Subscriptions without an end | P2 | code |
| FE-24 | No `OnPush`, methods computed in templates | P2 | code |
| FE-25 | `shared` depends on `routes` | P2 | code |
| FE-26 | Untyped code and private Angular API | P2 | code |
| FE-27 | Mixed styles: modules and standalone, two kinds of interceptors | P3 | code |
| FE-28 | Unused code | P3 | code |
| FE-29 | Dates in English, technical text in the interface | P2 | app |
| FE-30 | Tabs and links that do not work from the keyboard | P2 | code |
| FE-31 | Angular 17 is no longer supported | P2 | code |
| FE-32 | No linter, almost no tests | P2 | code |

## Bundle size

Raw sizes without compression, as of the review. With FE-01 and FE-02 fixed, the first page after sign-in downloads 513 kB of JavaScript. "After" was measured on a copy with FE-01 to FE-04 applied, without other changes. The 64 kB from FE-05 come on top of both columns.

| | Now | After |
|---|---|---|
| JavaScript for the first page after sign-in | 1066 kB | 502 kB |
| of it, the initial bundle | 419 kB | 368 kB |
| Global styles | 132 kB | 45 kB |

**FE-01.** `OverviewComponent` imports `CourseRoutingModule` only to use links, although `RouterLink` is enough. That module names the course components directly, so the bundler has to put them, Quill, Angular Material and the dialogs into the profile page. Tree shaking cannot remove code that is really referenced. One removed line saves 368 kB.

**FE-02.** `swiper/element/bundle` contains every Swiper module and calls `register()` when the file loads, so nothing can be shaken out: 186 kB. The approved mockup shows the courses as a grid, so the slider and the dependency can be removed.

**FE-03.** `indigo-pink.css` takes 86 kB of the 132 kB of global styles. Only `mat-menu` in the quiz builder uses Material. Either replace the menu with a plain select, or include the theme of one component.

**FE-04.** `AppModule` imports `AuthModule`, so both pages and the forms library are loaded by everyone, including those already signed in. Make the routes lazy.

**FE-05.** `provideAnimationsAsync('noop')` still downloads `@angular/animations/browser`, 64 kB. Spinner and toasts need the provider. Check whether both can work without it: ngx-toastr has a variant without animations, the spinner can be our own.

**FE-06.** `TextEditorComponent` imports `quill` directly, which cancels the lazy loading built into `ngx-quill`: 184 kB for every visitor of a course, including students who only read. Load the editor with `@defer` and remove the direct import. Quill also pulls in CommonJS packages, which is where the build warning comes from.

Smaller ones: `ngx-scrollbar` (48 kB) for one scrolled area that CSS can do; `lodash-es` (20 kB), which besides Quill serves one `isEqual` in the table; the background of the sign-in page is 262 kB.

## Routing

**FE-07.** There is no `**` route. An unknown address throws `NG04002` and leaves an empty white screen.

**FE-08.** `CoursesModule` imports `AssignmentModule` directly, so `loadChildren` for assignments loads nothing separately. The routes of the module are also added to `/courses`: `/courses/1` opens an assignment instead of a "not found" page. Take `AssignmentListComponent` out as a standalone component and remove the import.

**FE-09.** Course and assignment tabs live in a signal. Reloading the page or returning from a submission opens the first tab, and a link to the gradebook cannot be sent. Make the tabs child routes: this also splits their code.

**FE-10.** The guard calls `router.navigate(['login'])` and returns `false`. A link from a message leads to sign-in, and then to the profile. Return a `UrlTree` with `returnUrl`.

**FE-11.** `/login` and `/auth/login` show the same page, because the module is connected twice. A signed-in user should be sent to the profile.

**FE-12.** Routes only check that the user is signed in. The backend decides about access, but the interface should not open pages that are not meant for the role. The users page has no link at all: it opens only by typing the address.

**FE-13.** `navigate(['../../'])` without `relativeTo` counts from the root, so the user lands in the profile instead of the course.

**FE-14.** The breadcrumb has `<a href="">`, which reloads the whole application. Use `routerLink`. Still open: breadcrumbs always show one item, because nobody fills `MenuService`.

## Errors and wrong behaviour

**FE-15.** `HttpAuth` turns every error into `EMPTY`. `error` and `catchError` in components never run: 13 places wait for an error that will not come, and the user sees nothing. The cause of FE-17 and FE-19. Rethrow the error and show a common message in one interceptor. 401 is now handled in two places.

**FE-16.** `CourseInfoComponent.saveInfo` sends the category of the loaded course, not the one chosen in the form. The user sees "Успішна зміна", the category stays the same.

**FE-17.** When creating a category fails, `isSubmitting` stays `true`: the button is disabled forever and there is no message. Reset it in `finalize`.

**FE-18.** At zero the timer calls `submitQuiz()` every second until the page is closed, there is no `take` or flag. Before the first tick it shows a red 00:00.

**FE-19.** `submitQuiz` goes back to the assignment in `finalize`, so also when the request failed. Saving an answer fails silently too. Quick changes of an answer are sent in parallel, so an older one can arrive last: use `concatMap`.

**FE-20.** The table sends the filter, but `CourseStudentsComponent.fetchUsers` and `StudentGradebookComponent.fetchGradebook` ignore it. Typing a name changes nothing. The users page had the same problem: its column was called `userName`, while the service reads `searchTerm`.

**FE-21.** `LoaderService` counts all requests of the application, and pages hide their content while it is busy. Sending a quiz, for example, first removes the questions from the screen. Each page needs its own loading state.

**FE-22.** `logout()` removes the token but not the role in `AuthService`, so checks by role answer with the old value until the next sign-in or reload.

## Code

**FE-23.** `BreadcrumbComponent` subscribes to router events, `TableComponent` to the filter, the quiz builder to form changes, all without `takeUntilDestroyed`. The breadcrumb one really leaks: the router lives as long as the application.

**FE-24.** None of the 42 components uses `OnPush`. The quiz review calls search methods in the template for every option on every check.

**FE-25.** 11 imports go from `shared` to `routes`: dialogs, the header and the text editor use course and sign-in services. Because of this the bundler puts feature code into common files. Move the dialogs to their feature.

**FE-26.** About 60 uses of `any`. `ɵInternalFormsSharedModule` is a private Angular symbol and may disappear in any version.

**FE-27.** Two bootstrap configurations (`app.config.ts` is not used), `HttpClientModule` together with `provideHttpClient`, a class interceptor next to a functional one, `@Input` next to `input()`. The rules for new code are already in the frontend `CLAUDE.md`.

**FE-28.** Not used anywhere: `AttachmentComponent`, `GroupsComponent`, `StudentsComponent`, `FileUploadComponent`, `QuizServiceStore`, `app.config.ts`, most of `MenuService`. 16 `console` calls, one of them prints the groups on the registration page.

**FE-29.** The Ukrainian locale is not registered, so dates look like "Apr 12, 2005". The course page says "Edit mode", the quiz review shows the description with visible `<p>` tags.

**FE-30.** Course tabs are `li`, notifications are `div`, task names in the grades are `p` with `routerLink`. They cannot be reached with Tab. On the profile page a `button` lies inside an `a`.

**FE-31.** Support of Angular 17 ended in May 2025. New versions of libraries already need newer Angular: Lucide is pinned to 1.23.0 for this reason. Update one major version at a time.

**FE-32.** `angular-eslint` would find a large part of this list by itself. It is a new dependency and needs approval. There is one frontend test file.

## Order of fixing

1. **Quick and visible:** FE-01, FE-02, FE-07, FE-13, FE-14, FE-16, FE-17, FE-20.
2. **Errors and quizzes:** FE-15, then FE-18, FE-19, FE-21, FE-22 with tests.
3. **Routing together with the redesign of the pages:** FE-04, FE-08 to FE-12.
4. **The rest of the bundle:** FE-03, FE-05, FE-06.
5. **Platform:** FE-31, FE-32. The rest when the file is being edited.
