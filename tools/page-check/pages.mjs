const click = (text) => `(() => {
  const found = [...document.querySelectorAll('button, a, summary, [role=tab], li')]
    .filter((element) => element.textContent.trim().includes(${JSON.stringify(text)})).pop();
  if (!found) return 'nothing to click: ' + ${JSON.stringify(text)};
  found.click();
})()`;

const turnOnEditing = `(() => {
  const toggle = document.querySelector('.edit-checkbox input, [role=switch]');
  if (!toggle) return 'no editing toggle';
  toggle.click();
})()`;

export function pages(data) {
  const course = `/courses/course-details/${data.courseId}`;
  const assignment = `${course}/assignment`;
  const page = (name, url, user, ...steps) => ({ name, url, token: data.tokens[user], steps });

  return [
    page('login', '/login'),
    page('register', '/register'),
    page('profile-teacher', '/profile/overview', 'teacher'),
    page('profile-student', '/profile/overview', 'student'),
    page('courses', '/courses/course-list', 'teacher'),
    page('users', '/users', 'teacher'),
    page('course-teacher', course, 'teacher'),
    page('course-edit', course, 'teacher', turnOnEditing),
    page('course-student', course, 'student'),
    page('course-join', `/courses/course-details/${data.foreignCourseId}`, 'student'),
    page('course-people', course, 'teacher', click('Учасники')),
    page('gradebook', course, 'teacher', click('Оцінки')),
    page('grades-student', course, 'gradedStudent', click('Оцінки')),
    page('task-teacher', `${assignment}/${data.submittedTask}`, 'teacher'),
    page('task-grading', `${assignment}/${data.submittedTask}`, 'teacher', click('Оцінювання')),
    page('task-submit', `${assignment}/${data.openTask}`, 'student', click('Здати роботу')),
    page('task-graded', `${assignment}/${data.submittedTask}`, 'gradedStudent'),
    page('submission', `${assignment}/${data.submittedTask}/submission/${data.submission}`, 'teacher'),
    page('submission-graded', `${assignment}/${data.submittedTask}/submission/${data.gradedSubmission}`, 'teacher'),
    page('quiz-start', `${assignment}/${data.quiz}`, 'newcomer'),
    page('quiz-attempt', `${assignment}/${data.quiz}/attempt`, 'student'),
    page('quiz-review', `${assignment}/${data.quiz}/submission/quiz/${data.attempt}`, 'teacher'),
    page('dialog-course', '/profile/overview', 'teacher', click('Створити курс')),
    page('dialog-category', '/profile/overview', 'teacher', click('Створити курс'), click('Створити категорію')),
    page('dialog-section', course, 'teacher', turnOnEditing, click('Створити секцію')),
    page('dialog-task', course, 'teacher', turnOnEditing, click('Створити завдання')),
    page('dialog-quiz', course, 'teacher', turnOnEditing, click('Створити тест'), click('Створити звичайне')),
  ];
}
