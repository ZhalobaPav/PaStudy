import { randomBytes } from 'node:crypto';

const AssignmentType = { Quiz: 1, Task: 2 };
const QuestionType = { SingleChoice: 0, Matching: 2 };

const teacher = ['t@example.test', 'Олена', 'Коваленко', 'Ігорівна'];
const students = [
  ['s@example.test', 'Марія', 'Шевченко', 'Олегівна'],
  ['s2@example.test', 'Іван', 'Бондаренко', 'Сергійович'],
  ['s3@example.test', 'Софія', 'Ткаченко', 'Андріївна'],
  ['s4@example.test', 'Дмитро', 'Кравець', 'Юрійович'],
  ['s5@example.test', 'Юлія', 'Поліщук', 'Василівна'],
];
const categories = ['Програмування', 'Математика', 'Гуманітарні науки'];
const courses = [
  ['Основи веброзробки', 'HTML, CSS і JavaScript: від першої сторінки до невеликого застосунку.', 1],
  ['Бази даних', 'Проєктування схем, SQL-запити та індекси.', 1],
  ['Лінійна алгебра', 'Матриці, вектори та системи рівнянь.', 2],
  ['Математичний аналіз', 'Границі, похідні та інтеграли.', 2],
  ['Історія України', 'Від Київської Русі до сучасності.', 3],
];

const inDays = (days) => new Date(Date.now() + days * 86_400_000).toISOString().slice(0, 19);

export async function seed({ sql, call }) {
  const password = `Aa1!${randomBytes(8).toString('hex')}`;

  sql(`INSERT INTO [Group] (GroupNumber, InstitutionNumber, Year, Faculty, Speciality, CuratorOfGroupId, Created, LastModified)
       VALUES ('KH-21', '1', 2026, 'F', 'S', 0, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET())`);
  const groupId = Number(sql('SELECT MAX(Id) FROM [Group]'));

  for (const [email, firstName, lastName, middleName] of [teacher, ...students]) {
    await call('POST', '/api/Auth/register', {
      email, password, confirmPassword: password, firstName, lastName, middleName, groupId,
      displayName: firstName, dateOfBirth: '2005-04-12T00:00:00', phoneNumber: '+380501112233', role: 0,
    });
  }
  makeTeacher(sql, teacher[0]);

  const login = async (email) => (await call('POST', '/api/Auth/login', { email, password })).token;
  const [teacherToken, studentToken, gradedToken, newcomerToken] = await Promise.all(
    [teacher[0], students[0][0], students[1][0], students[2][0]].map(login),
  );

  for (const name of categories) await call('POST', '/api/Category', { name }, teacherToken);

  const courseIds = [];
  for (const [title, description, categoryId] of courses) {
    const course = await call('POST', '/api/Courses', { title, description: `<p>${description}</p>`, categoryId }, teacherToken);
    courseIds.push(course.id);
  }
  const emails = students.map(([email]) => email);
  for (const courseId of courseIds.slice(0, 3)) await call('POST', '/api/Courses/bulk-enroll', { courseId, emails }, teacherToken);

  const courseId = courseIds[0];
  const section = async (title, description) =>
    (await call('POST', '/api/Assignment/section', { title, description, courseId }, teacherToken)).data.id;
  const assignment = async (body) => (await call('POST', '/api/Assignment', body, teacherToken)).data.id;

  const firstWeek = await section('Тиждень 1. Знайомство з HTML', 'Структура документа та базові теги');
  const secondWeek = await section('Тиждень 2. Стилі та макети', 'CSS, flexbox і grid');
  const description =
    '<p>Створіть сторінку, використовуючи лише семантичні теги.</p><ul><li>заголовок і навігація</li><li>блок «Про мене»</li><li>форма зворотного звʼязку</li></ul>';

  const submittedTask = await assignment({
    title: 'Сторінка-візитка', description, assignmentType: AssignmentType.Task, sectionId: firstWeek, maxPoints: 20, dueDate: inDays(20),
  });
  const quiz = await assignment({
    title: 'Тест: основи HTML', description: '<p>Перевірте, як засвоїли перший тиждень.</p>',
    assignmentType: AssignmentType.Quiz, sectionId: firstWeek, maxPoints: 10, dueDate: inDays(15),
    quizInfo: { questions: questions(), shuffleQuestions: false, timeLimitMinutes: 15 },
  });
  const openTask = await assignment({
    title: 'Адаптивний макет на grid', description, assignmentType: AssignmentType.Task, sectionId: secondWeek, maxPoints: 30, dueDate: inDays(32),
  });

  for (const token of [studentToken, gradedToken]) {
    await call('POST', '/api/Submission', {
      assignmentId: submittedTask, assignmentType: AssignmentType.Task,
      taskSubmission: { studentNotes: '<p>Використано header, main і footer. Форму зроблено з перевіркою полів.</p>', attachments: [] },
    }, token);
  }
  const submissions = await call('GET', `/api/Submission?AssignmentId=${submittedTask}`, undefined, teacherToken);
  const byStudent = (lastName) => submissions.find((submission) => JSON.stringify(submission).includes(lastName)).id;
  const gradedSubmission = byStudent(students[1][2]);
  await call('PUT', '/api/Submission', {
    submissionId: gradedSubmission, grade: 18, teacherFeedback: '<p>Чудова робота, додайте підписи до полів.</p>',
  }, teacherToken);

  return {
    tokens: { teacher: teacherToken, student: studentToken, gradedStudent: gradedToken, newcomer: newcomerToken },
    courseId, foreignCourseId: courseIds.at(-1), submittedTask, openTask, quiz,
    submission: byStudent(students[0][2]), gradedSubmission,
    attempt: await finishAttempt(call, quiz, gradedToken),
  };
}

function makeTeacher(sql, email) {
  sql(`IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'Teacher')
         INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES (NEWID(), 'Teacher', 'TEACHER');
       DECLARE @id nvarchar(450) = (SELECT Id FROM AspNetUsers WHERE Email = '${email}');
       INSERT INTO [Teacher] (UserId, LastName, FirstName, MiddleName, Created, LastModified)
         SELECT UserId, LastName, FirstName, MiddleName, Created, LastModified FROM [Student] WHERE UserId = @id;
       DELETE FROM [Student] WHERE UserId = @id;
       DELETE FROM AspNetUserRoles WHERE UserId = @id;
       INSERT INTO AspNetUserRoles (UserId, RoleId) SELECT @id, Id FROM AspNetRoles WHERE Name = 'Teacher'`);
}

function questions() {
  const option = (text, isCorrect) => ({ text, isCorrect });
  const pair = (leftSide, rightSide) => ({ leftSide, rightSide });
  return [
    {
      text: 'Які теги є семантичними?', points: 5, type: QuestionType.SingleChoice,
      choiceInfo: { options: [option('<article>', true), option('<div>', false), option('<nav>', true), option('<span>', false)] },
    },
    {
      text: 'Встановіть відповідність між тегом і призначенням', points: 5, type: QuestionType.Matching,
      matchingInfo: { pairs: [pair('<a>', 'Посилання'), pair('<img>', 'Зображення'), pair('<ul>', 'Список')] },
    },
  ];
}

async function finishAttempt(call, quiz, token) {
  const { attemptId, questions } = await call('POST', `/api/Assignment/quiz/${quiz}/startAttempt`, {}, token);
  const url = `/api/Assignment/attempts/${attemptId}`;
  const choice = questions.find(({ type }) => type === QuestionType.SingleChoice);
  const matching = questions.find(({ type }) => type === QuestionType.Matching);
  const selectedOptionIds = choice.choiceInfo.options.filter(({ text }) => ['<article>', '<div>'].includes(text)).map(({ id }) => id);
  const matchingAnswers = Object.fromEntries(matching.matchingInfo.leftSide.map(({ id }) => [id, '2']));
  await call('PATCH', url, { questionId: choice.id, selectedOptionIds }, token);
  await call('PATCH', url, { questionId: matching.id, matchingAnswers }, token);
  await call('POST', `${url}/submit`, {}, token);
  return attemptId;
}
