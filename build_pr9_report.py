from pathlib import Path
from textwrap import wrap

from PIL import Image, ImageDraw, ImageFont
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Inches, Pt, RGBColor


ROOT = Path(__file__).resolve().parent
REPORTS = ROOT / "Reports"
SHOTS = REPORTS / "pr9_screenshots"
OUT = ROOT / "звіт9_Міщук_Артем_Віталійович.docx"
REPORT_MD = ROOT / "REPORT.md"


def font(path: str, size: int):
    try:
        return ImageFont.truetype(path, size)
    except OSError:
        return ImageFont.load_default()


MONO = font(r"C:\Windows\Fonts\consola.ttf", 20)
BOLD = font(r"C:\Windows\Fonts\arialbd.ttf", 28)
SMALL = font(r"C:\Windows\Fonts\arial.ttf", 18)


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8", errors="replace")


def pick_between(text: str, start: str, end: str | None = None, limit: int = 42) -> str:
    lines = text.splitlines()
    begin = 0
    for i, line in enumerate(lines):
        if start in line:
            begin = i
            break
    finish = min(len(lines), begin + limit)
    if end:
        for i in range(begin + 1, min(len(lines), begin + limit + 40)):
            if end in lines[i]:
                finish = i
                break
    return "\n".join(lines[begin:finish]).strip()


def code_excerpt(path: Path, markers: list[str], context: int = 4, limit: int = 45) -> str:
    lines = path.read_text(encoding="utf-8", errors="replace").splitlines()
    selected: list[str] = []
    used: set[int] = set()
    for marker in markers:
        for i, line in enumerate(lines):
            if marker in line:
                start = max(0, i - context)
                stop = min(len(lines), i + context + 14)
                for j in range(start, stop):
                    if j not in used:
                        selected.append(f"{j + 1:>4}: {lines[j]}")
                        used.add(j)
                selected.append("")
                break
    return "\n".join(selected[:limit]).strip()


def screenshot(title: str, body: str, filename: str, width: int = 1320) -> Path:
    SHOTS.mkdir(parents=True, exist_ok=True)
    body_lines: list[str] = []
    for raw in body.splitlines():
        if len(raw) <= 105:
            body_lines.append(raw)
        else:
            body_lines.extend(wrap(raw, width=105, replace_whitespace=False))

    line_h = 26
    pad = 34
    title_h = 58
    height = max(260, pad * 2 + title_h + line_h * (len(body_lines) + 1))
    img = Image.new("RGB", (width, height), "#f7f7f2")
    draw = ImageDraw.Draw(img)
    draw.rectangle([0, 0, width, title_h + 18], fill="#243642")
    draw.text((pad, 18), title, fill="#ffffff", font=BOLD)
    draw.text((pad, title_h + 22), body, fill="#172026", font=MONO, spacing=5)
    draw.text((width - 280, height - 30), "Практична робота №9", fill="#667085", font=SMALL)
    out = SHOTS / filename
    img.save(out)
    return out


def style_doc(doc: Document):
    section = doc.sections[0]
    section.top_margin = Inches(0.7)
    section.bottom_margin = Inches(0.7)
    section.left_margin = Inches(0.8)
    section.right_margin = Inches(0.8)

    normal = doc.styles["Normal"]
    normal.font.name = "Arial"
    normal.font.size = Pt(11)
    normal.paragraph_format.space_after = Pt(6)

    for style_name, size, color in [
        ("Heading 1", 16, RGBColor(31, 78, 121)),
        ("Heading 2", 13, RGBColor(55, 85, 35)),
    ]:
        style = doc.styles[style_name]
        style.font.name = "Arial"
        style.font.size = Pt(size)
        style.font.bold = True
        style.font.color.rgb = color


def add_title(doc: Document):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run("Практична робота №9")
    run.bold = True
    run.font.name = "Arial"
    run.font.size = Pt(20)
    run.font.color.rgb = RGBColor(31, 78, 121)

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run("Тема: Робота з делегатами")
    run.bold = True
    run.font.name = "Arial"
    run.font.size = Pt(14)


def add_figure(doc: Document, path: Path, caption: str):
    doc.add_picture(str(path), width=Inches(6.45))
    p = doc.add_paragraph(caption)
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    for run in p.runs:
        run.italic = True
        run.font.size = Pt(10)


def add_code_table(doc: Document, title: str, code: str):
    doc.add_paragraph(title, style="Heading 2")
    table = doc.add_table(rows=1, cols=1)
    table.style = "Table Grid"
    cell = table.cell(0, 0)
    cell.text = code
    for paragraph in cell.paragraphs:
        for run in paragraph.runs:
            run.font.name = "Consolas"
            run.font.size = Pt(8)


def main():
    REPORTS.mkdir(exist_ok=True)
    console = read(REPORTS / "pr9_console_output.txt")
    build = read(REPORTS / "pr9_build_output.txt")
    git_log = read(REPORTS / "pr9_git_log.txt")

    shots = [
        screenshot("Меню практичної роботи №9", pick_between(console, "╔", "Ваш вибір:", 86), "01_menu.png"),
        screenshot("Демонстрація системи подій", pick_between(console, "--- ДЕМОНСТРАЦІЯ СИСТЕМИ ПОДІЙ ---", "Натисніть", 35), "02_events.png"),
        screenshot("Фільтрація через Predicate<Student>", pick_between(console, "--- ФІЛЬТР ЧЕРЕЗ Predicate<Student> ---", "Натисніть", 30), "03_predicate.png"),
        screenshot("Звіт через Func<StudentGroup, string>", pick_between(console, "--- ЗВІТ ЧЕРЕЗ Func<StudentGroup, string> ---", "Натисніть", 28), "04_func_report.png"),
        screenshot("Лямбда-сортування та callback", pick_between(console, "--- СОРТУВАННЯ ЛЯМБДА-ВИРАЗАМИ ---", "Натисніть", 42), "05_lambda_sort.png"),
        screenshot("Історія подій", pick_between(console, "--- ІСТОРІЯ ПОДІЙ ---", "Натисніть", 40), "06_history.png"),
        screenshot("Успішна збірка", build.strip(), "07_build.png"),
        screenshot("Git log", git_log.strip(), "08_git.png"),
        screenshot(
            "Код делегатів і подій",
            code_excerpt(ROOT / "DelegatesEvents.cs", ["delegate void StudentOperation", "class NotificationSystem"], context=1, limit=44),
            "09_code_events.png",
        ),
        screenshot(
            "Код інтеграції в StudentGroup",
            code_excerpt(ROOT / "StudentGroup.cs", ["public event EventHandler<StudentEventArgs>?", "PerformOperationOnStudents", "GenerateReport"], context=2, limit=48),
            "10_code_group.png",
        ),
    ]

    doc = Document()
    style_doc(doc)
    add_title(doc)
    doc.add_paragraph(
        "Мета роботи: опанувати делегати, події, лямбда-вирази та вбудовані типи Action, Func, Predicate у C# на базі системи Student Group Management System."
    )

    doc.add_paragraph("Виконання роботи", style="Heading 1")
    doc.add_paragraph(
        "У проєкт додано власні делегати StudentOperation і GroupOperation, класи StudentEventArgs, GroupReportEventArgs, GradeChangedEventArgs та NotificationSystem. "
        "У StudentGroup реалізовано події StudentAdded, StudentRemoved, GradeChanged, історію подій, методи з Predicate, Action і Func, а також сортування через лямбда-вирази. "
        "У Student додано подію AverageGradeChanged. Меню розширено пунктами 53-60."
    )

    captions = [
        "Рисунок 9.1 - Меню практичної роботи з пунктами 53-60",
        "Рисунок 9.2 - Події StudentAdded, StudentRemoved і GradeChanged",
        "Рисунок 9.3 - Фільтрація студентів через Predicate<Student>",
        "Рисунок 9.4 - Генерація звіту через Func<StudentGroup, string>",
        "Рисунок 9.5 - Сортування лямбда-виразами та callback-механізми",
        "Рисунок 9.6 - Історія подій групи та NotificationSystem",
        "Рисунок 9.7 - Успішна збірка проєкту",
        "Рисунок 9.8 - Git log --oneline --graph --all",
        "Рисунок 9.9 - Фрагмент коду делегатів та NotificationSystem",
        "Рисунок 9.10 - Фрагмент інтеграції делегатів у StudentGroup",
    ]
    for shot, caption in zip(shots, captions):
        add_figure(doc, shot, caption)

    doc.add_paragraph("Лістинги коду", style="Heading 1")
    add_code_table(doc, "Лістинг коду DelegatesEvents.cs:", code_excerpt(ROOT / "DelegatesEvents.cs", ["delegate void StudentOperation", "NotifyStudentAdded", "GetHistoryReport"], limit=55))
    add_code_table(doc, "Лістинг коду StudentGroup.cs:", code_excerpt(ROOT / "StudentGroup.cs", ["PerformOperationOnStudents", "FilterStudents", "SortStudentsBy", "GenerateReport"], limit=55))
    add_code_table(doc, "Лістинг коду Student.cs:", code_excerpt(ROOT / "Student.cs", ["AverageGradeChanged", "UpdateAverageGrade"], limit=35))
    add_code_table(doc, "Лістинг коду Menu.cs:", code_excerpt(ROOT / "Menu.cs", ['case "53"', "ApplyPredicateFilter", "GenerateReportWithFunc", "TestCallbacks"], limit=55))

    doc.add_paragraph("Відповіді на питання до звіту", style="Heading 1")
    answers = [
        ("1. Що таке делегат у C#? Чим він схожий і чим відрізняється від вказівника на функцію?",
         "Делегат - це типобезпечне посилання на метод із заданою сигнатурою. Він схожий на вказівник на функцію тим, що може зберігати метод для подальшого виклику, але відрізняється контролем типів, підтримкою об'єктних методів і багатовіщальності."),
        ("2. Поясніть різницю між делегатом та подією (event).",
         "Делегат можна викликати напряму, якщо він доступний. Подія обмежує доступ: зовнішній код може лише підписатися або відписатися, а виклик виконує клас-власник."),
        ("3. Наведіть приклади використання Action<>, Func<> та Predicate<> у вашому коді.",
         "Action<Student> використано для операції над студентами, Func<StudentGroup,string> - для генерації звіту, Func<Student,double> - для обчислення показника, Predicate<Student> - для фільтрів відмінників і боржників."),
        ("4. Як працює багатовіщальний делегат? Де ви його застосовували?",
         "Багатовіщальний делегат містить список методів і викликає їх послідовно. У роботі до StudentAdded підключено кілька підписників, які одночасно виводять повідомлення і перевіряють бал."),
        ("5. Поясніть механізм лямбда-виразів. Наведіть 3-4 приклади з роботи.",
         "Лямбда-вираз - короткий спосіб описати анонімний метод. Приклади: student => student.AverageGrade >= 90, s => s.FullName, group => group.AverageGroupGrade, student => Console.WriteLine(student.FullName)."),
        ("6. Як ви використовували події в системі студентів?",
         "У StudentGroup події спрацьовують при додаванні, видаленні та зміні оцінки. У Student подія AverageGradeChanged викликається після UpdateAverageGrade. NotificationSystem приймає ці події та веде історію."),
        ("7. Які труднощі виникали під час роботи з делегатами та як їх вирішували?",
         "Потрібно було правильно розмежувати делегати для операцій і події для сповіщень, а також не втратити підписки після завантаження групи. Для цього створено WireDelegateEvents і окремий NotificationSystem."),
        ("8. Що нового ви дізналися під час виконання цієї практичної роботи?",
         "Було закріплено роботу з event, multicast delegate, Action, Func, Predicate, callback-механізмами та лямбда-виразами в реальному меню програми."),
    ]
    for q, a in answers:
        p = doc.add_paragraph()
        p.add_run(q).bold = True
        doc.add_paragraph(a)

    doc.add_paragraph("Контрольні питання", style="Heading 1")
    controls = [
        ("1. Що відбувається при додаванні кількох методів до одного делегата?", "Формується invocation list, і всі методи викликаються послідовно."),
        ("2. Чому події оголошуються з ключовим словом event?", "Щоб зовнішній код не міг напряму викликати або перезаписати список підписників."),
        ("3. У чому перевага вбудованих делегатів?", "Вони зменшують кількість власних типів і роблять код коротшим та зрозумілішим."),
        ("4. Як працює замикання у лямбда-виразах?", "Лямбда може захопити змінні з навколишньої області та використовувати їх під час виклику."),
        ("5. Чи можна використовувати делегати для асинхронного програмування?", "Так, делегати й callback-и можуть запускати або завершувати асинхронні операції, зокрема разом із Task."),
        ("6. Що таке multicast delegate?", "Це делегат із кількома підписаними методами."),
        ("7. Коли краще використовувати події, а коли просто делегати?", "Події краще для сповіщень між об'єктами, а делегати - для передавання алгоритму або callback-операції."),
    ]
    for q, a in controls:
        p = doc.add_paragraph()
        p.add_run(q).bold = True
        doc.add_paragraph(a)

    doc.add_paragraph("Git", style="Heading 1")
    doc.add_paragraph("Скріншот git log --oneline --graph --all додано у звіт. Посилання на репозиторій: https://github.com/konzatsuri/Pracktuchna_9_Mishchuk_Artem.git")

    doc.add_paragraph("Висновок", style="Heading 1")
    doc.add_paragraph(
        "У результаті виконання практичної роботи систему керування студентською групою розширено модулем делегатів і подій. "
        "Реалізовано власні делегати, систему сповіщень, багатовіщальні події, фільтрацію Predicate, генерацію звітів Func, операції Action, callback-и та сортування лямбда-виразами."
    )

    doc.save(OUT)

    REPORT_MD.write_text(
        "# Практична робота №9\n\n"
        "Реалізовано делегати, події, Action, Func, Predicate, лямбда-сортування, callback-и та історію подій.\n\n"
        "Фінальний звіт: `звіт9_Міщук_Артем_Віталійович.docx`.\n",
        encoding="utf-8",
    )


if __name__ == "__main__":
    main()
