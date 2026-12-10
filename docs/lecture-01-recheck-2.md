---
object: course/chapter-01/lecture-01.md
verdict: да
rubric: material-lecture@1
object_sha: sha256:52e5dbe647880f927590bb0396e1988159b168817258994cf0937284ca26fb11
reviewed_at: 2026-12-10
reviewer: methodist-agent
model: opencode-go/deepseek-v4.1-flash
rework: 2
return_to: none
scores:
  topic: 5
  facts: 5
  mechanics: 5
  code: 5
  structure: 4
  sources: 5
---

Рубрика: material-lecture@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| topic | 5 | 4 | Разделы 1–7 полностью раскрывают тему 1-l1 (2 ч) и результаты ПК 1.2, ОК 2 (`lecture-01.md:1-47`, `lecture-01.md:984-995`) |
| facts | 5 | 5 | Все определения, битовые маски, размеры типов, коды ошибок CS0818/CS0029/CS0220 и выводы программ достоверны; `exec_examples.py` — ошибок 0 |
| mechanics | 5 | 3 | В каждом разделе объяснены причины поведения: перенос бита в `0x7FFFFFFF` (`lecture-01.md:337-340`), двоичная и десятичная мантисса (`lecture-01.md:443-448`), пул интернирования строк (`lecture-01.md:730-738`), структура `Nullable<T>` и упаковка (`lecture-01.md:843-858`) |
| code | 5 | 4 | Все 9 примеров снабжены языковой разметкой и фактическим консольным выводом; прогон `exec_examples.py` прошёл без ошибок и предупреждений |
| structure | 4 | 3 | Единый каркас из 7 разделов («Зачем», «Идея», «Как это работает», «Пример и разбор», «Типичная ошибка», «Проверьте себя»), резюме и контрольные вопросы; мелкие шероховатости в путях к схеме и локализации вывода `parse` |
| sources | 5 | 3 | 9 ключей в frontmatter (`lecture-01.md:11-20`) совпадают с прямыми ссылками на официальную документацию Microsoft Learn в разделе «Материалы» (`lecture-01.md:1035-1045`) |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| minor | `course/chapter-01/lecture-01.md:22` | Презентация `course/chapter-01/presentation-01.md`, указанная в frontmatter, ещё не написана | Подготовить `presentation-01.md` на этапе создания презентации занятия `1-l1` | Вывод `check_materials.py`: `WARNING course/chapter-01/lecture-01.md: презентация ещё не написана: course/chapter-01/presentation-01.md` |
| minor | `course/chapter-01/lecture-01.md:650-668` | В примере `samples/parse` переменная `comma` печатается через `Console.WriteLine(comma)` без явной культуры, из-за чего в выводе обе строки показаны с точкой (`3.14`), хотя в строке 583 того же раздела указано «даёт 3,14» | Явно форматировать вывод через `ToString(CultureInfo.GetCultureInfo("ru-RU"))` или пояснить в разборе, что `Console.WriteLine` использует текущую инвариантную/системную локаль процесса | `lecture-01.md:582-583`, `lecture-01.md:649-650`, `lecture-01.md:667-668` |
| minor | `course/chapter-01/lecture-01.md:860`, `course/chapter-01/lecture-01.md:1047` | Встраивание иллюстрации использует относительный путь `assets/visuals/chapter-01/value-vs-reference.png` (относительно `course/chapter-01/`), а в разделе «Материалы» указан путь от корня репозитория к `.svg` (`course/chapter-01/assets/visuals/chapter-01/value-vs-reference.svg`) с дублированием сегмента `chapter-01` | Привести ссылки на визуал к единому виду и указать оба формата (`.png` и исходник `.svg`) единообразно | `lecture-01.md:860`, `lecture-01.md:1047` |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/check_materials.py .` | 0 | Материалы: ошибок нет, предупреждений 1 (`presentation-01.md` ещё не написана) |
| `python3 scripts/exec_examples.py . --only course/chapter-01/lecture-01.md` | 0 | Исполняемая документация: файлов 1, ошибок 0, предупреждений 0 |

**Можно ли отдавать преподавателю:** да
