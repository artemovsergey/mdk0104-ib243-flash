---
object: course/chapter-01/lecture-01.md
verdict: да
rubric: material-lecture@1
object_sha: sha256:ad41a563eda035674b32f394650a5c28f494556c686b8b8e1a497d6d24c9e358
reviewed_at: 2026-12-11
reviewer: methodist-agent
model: opencode-go/deepseek-v4.1-flash
rework: 3
return_to: none
scores:
  topic: 4
  facts: 5
  mechanics: 5
  code: 5
  structure: 4
  sources: 4
---

## Проверка исправлений

| Находка | Статус | Чем подтверждено |
|---------|--------|------------------|
| blocker: «на машине без SDK команда `dotnet` не найдена вовсе» | устранена | `lecture-01.md:169–173` теперь разделяет три состояния: runtime без SDK (`dotnet` есть, `dotnet run` сообщает об отсутствии SDK, готовая сборка идёт через apphost или `dotnet Sample.dll`); .NET не установлен (нет и `dotnet`). Противоречия со строками 79–83 больше нет: runtime описан как достаточный для запуска, SDK — как необходимый для сборки. |
| major: вывод `3.14` зависел от текущей культуры | устранена | `lecture-01.md:647–651` разбор и печать выполняются в явной культуре: `dot.ToString(CultureInfo.InvariantCulture)` и `comma.ToString(CultureInfo.GetCultureInfo("ru-RU"))`. Блок вывода `663–671` показывает `3.14` и `3,14`; пояснение `675–679` прямо говорит, что вывод не зависит от настроек машины. Код в `assets/exec/1-l1/samples/parse/Program.cs` совпадает с фрагментом лекции. |

Прогоны (свежие, по этому отпечатку файла):

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/check_materials.py .` | 0 | ошибок нет; одно предупреждение — `presentation-01.md` ещё не написана (следующий этап) |
| `python3 scripts/exec_examples.py . --only course/chapter-01/lecture-01.md` | 0 | файлов 1, ошибок 0, предупреждений 0 |

`exec_examples.py` сверяет фактический stdout со строкой вывода, то есть `3,14` получено реальным прогоном на машине с ru-RU, а не переписано в текст.

## Остаточные замечания

По двум проверяемым находкам — нет. Ранее отмеченный minor (частичное дублирование финальных контрольных вопросов) не входил в предмет этой перепроверки и не влияет на вердикт.

**Можно ли отдавать преподавателю:** да
