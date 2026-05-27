# Практична робота №9

## Тема
Робота з делегатами.

## Виконано
- Створено делегати `StudentOperation` і `GroupOperation`.
- Реалізовано `NotificationSystem` та події `StudentAdded`, `StudentRemoved`, `ReportGenerated`.
- У `StudentGroup` додано події `StudentAdded`, `StudentRemoved`, `GradeChanged`.
- У `Student` додано подію `AverageGradeChanged`.
- Використано `Predicate<Student>`, `Action<Student>`, `Func<Student, double>` і `Func<StudentGroup, string>`.
- Меню розширено пунктами 53-60.
- Індивідуальний варіант: варіант 1, система сповіщень.

## Git
Створено обов'язкові гілки:
`develop`, `feature/delegates-core`, `feature/events-system`, `feature/lambda-predicates`,
`feature/func-action-integration`, `feature/studentgroup-events`, `feature/menu-delegates`,
`feature/variant-1`, `refactor/delegates-cleanup`.

Використано Conventional Commits. Кількість комітів у роботі: 24 (25 разом з початковим `Initial commit`).

Скріншот `git log --oneline --graph --all`:

![Git log graph](Reports/pr9_screenshots/08_git.png)

Посилання на репозиторій:
https://github.com/konzatsuri/Pracktuchna_9_Mishchuk_Artem.git

Фінальний Word-звіт: `звіт9_Міщук_Артем_Віталійович.docx`.
