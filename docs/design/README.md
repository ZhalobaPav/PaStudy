# Design

The reference look for all pages. All mockups together: open `preview.html` in a browser. To work on a page, its own file and `design.css` are enough; do not read `preview.html`, it is large and repeats the rest.

The mockups are in Ukrainian because they show the text users see.

## Rules

- **Colours, sizes and fonts** come from the variables at the top of `design.css`.
- **Blue** only for actions, links and the active item. **Red** for errors, deletion and the grade. **Green** means done, **yellow** means waiting.
- **One primary button** (`.btn.primary`) per screen or dialog.
- **Podkova** for `h1`, `h2`, the logo, course names on covers, the grade and the timer. Everything else is Golos Text.
- **Shadow** only on what lies on top: a dialog, a menu.
- **The grade in a red circle** is the only decoration. We add no others.
- **Icons** from Lucide, one per meaning, never emoji or text symbols. The mockups load it as a font, the app uses SVG components.
- **On a phone** table rows become cards and a dialog opens from the bottom.
- **Every list** has the states from `states.html`.

## What is where

| Files | Pages |
|---|---|
| `login`, `register` | Sign-in and registration |
| `profile-teacher`, `profile-student` | Profile, notification list |
| `courses`, `users` | Lists with search |
| `course-*`, `gradebook`, `grades-student` | Course, members, grades |
| `task-*`, `submission*` | Task, submitting, grading |
| `quiz-*` | Quiz: start, attempt, result |
| `dialog-*` | Creation dialogs |
| `states` | Loading, empty, error |

The mockups show the look, not code to copy: the app's markup uses Tailwind, complex elements come from Angular Material.
