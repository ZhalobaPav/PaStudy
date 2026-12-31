# Frontend (Angular 17)

## Commands (from this folder)

```powershell
npm ci
npm start
npm run build
npm test -- --watch=false --browsers=ChromeHeadless
npm run format
npm run lint
```

In development the API is expected at `https://localhost:5000/api`.

## Structure

- `core/`: things that exist once per app: interceptors, base HTTP, the menu.
- `shared/`: reusable components, pipes, directives, models. Imports nothing from `routes/`.
- `routes/<feature>/`: pages, services and models of a feature. Features do not import each other, shared parts go to `shared/`.

## Components

- New components are standalone, with `ChangeDetectionStrategy.OnPush`. Do not create new `NgModule`s.
- Dependencies through `inject()`, not the constructor.
- State in signals: `signal`, `computed`. `effect` only for side effects, not for computing other state.
- Inputs through `input()` / `input.required()`, outputs through `output()`.
- In templates `@if`, `@for` with `track` by id, `@switch`. Do not call computing methods in a template, use `computed`.
- The page loads the data, nested components get it through inputs.
- Feature routes are lazy: `loadComponent` or `loadChildren` with a `*.routes.ts` file.

## Data and RxJS

- HTTP requests only in services, not in components. The URL is relative, an interceptor adds the base address.
- RxJS for requests and events, signals for state. Connect them with `toSignal`.
- Every manual `subscribe` has `takeUntilDestroyed`. No nested `subscribe`, use `switchMap` and the like.
- Only `AuthService` and the interceptor read and write the token.

## Types

- No `any`. If the type is unknown, `unknown` with narrowing.
- Models match the backend DTOs, including `null`.

## Forms

Only reactive and typed. Validators needed by several forms go to `shared/`. The submit button is disabled while the request is running.

## Errors and states

- The interceptor handles common errors (401, 403, 500, no network). A component handles only what concerns its form.
- Every screen with data has loading, error and empty list states.
- Do not show the user the technical text of an error.

## Styles and accessibility

- Take the look from the page mockup in `docs/design/` (at the repository root), not from the existing styles. Do not read `preview.html`, it is large.
- Colours, sizes and fonts only from `src/base_styles/tokens.scss`. Tailwind has the same names (`text-muted`, `bg-tint`); the standard palette such as `gray-500` does not exist.
- Ready-made classes in `base.styles.scss`: `.btn` (`primary`, `danger`, `link`, `icon`), `.field`, `.input`, `.error`, `.modal-card` (`lg`). `aria-invalid` marks a field error.
- Markup and spacing with Tailwind. Complex elements (dialog, table, date) from Angular Material. SCSS only for what utilities cannot do.
- Icons from `@lucide/angular`: import the component and write `<svg lucideBell></svg>`. The default size is 20. The version is pinned to 1.23.0: later ones need Angular 18.
- Clickable things are `button` or `a`, not `div`. Fields have a `label`, icon buttons have an `aria-label`.
- Show HTML from the editor only through `[innerHTML]`, without `bypassSecurityTrustHtml`.

## Names

Files in `kebab-case` with the type in the name: `course-list.component.ts`, `course.service.ts`. An observable ends in `$`, a signal has no suffix.

## Quirks of this code

- `HttpAuth` swallows errors: it returns `EMPTY`, so `error` and `catchError` in a component never fire and the stream just completes. An error state cannot be shown with it, `HttpAuth` has to be changed first.
- `core/interceptors/auth.intercept.ts` adds the API address, `token.intereceptor.ts` adds the token.
- The sign-in page opens both as `/login` and as `/auth/login`: `AuthModule` is also imported in `AppModule`.
- The app starts through `AppModule`. `app.config.ts` is not used, add global providers to the module.
- Empty stubs: `routes/groups/groups.component`, `routes/students`.
- ESLint 8 and `angular-eslint` 17 are pinned: later ones need a newer Angular. `npm run lint` has a warning limit: lower it in `package.json` when you remove warnings, never raise it.
- Budget and `quill-delta` build warnings are old.
