---
object: course/chapter-01/practice-01.md
verdict: да
rubric: material-practice@1
object_sha: sha256:c469e02ab8eec9d1f33a0314bee2244f4d98d2e1f2e7fdf5b3995bba751a7047
reviewed_at: 2026-12-11
reviewer: methodist-agent
model: DeepSeek V4.1 Flash 1017 — 32.4
rework: 0
return_to: none
scores:
  outcomes: 5
  walkthrough: 5
  variants: 5
  reference: 5
  criteria: 4
  environment: 4
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 5 | 4 | `practice-01.md:7-16` и `plan.yml:93-112`: id `1-p1`, пререквизит `1-l1`, ПК 1.2 и ОК 2 совпадают; шаги 2–5 тренируют разбор строк, `decimal`, `decimal?` и `checked` — ровно заявленный результат |
| walkthrough | 5 | 5 | `docs/student-run-1-p1.md:3-10,17-29`: verdict `да`, 8 шагов, 51 тест, 193 с машинного времени — в пределах 2 ч |
| variants | 5 | 4 | `practice-01.md:769-785`: 15 наборов одного контракта, у каждого свой ввод, ожидаемый вывод и дополнительные проверки; `solutions/practice-01/check-variants.sh:14-28` содержит те же 15 наборов |
| reference | 5 | 5 | `solutions/practice-01/src/RentalCalc/RentalCalculator.cs` совпадает с кодом практики (`practice-01.md:209-239,325-354,416-432,482-487`); 51 тест зелёный по `docs/student-run-1-p1.md:17-23`; стартовый код даёт `Failed: 34` (`solutions/practice-01/README.md:57-69`) |
| criteria | 4 | 4 | `practice-01.md:791-804`: 10 критериев, сумма 100, каждый проверяется командой; для оценки 5 рубрика ожидает 2–5 критериев, поэтому не 5 |
| environment | 4 | 4 | `practice-01.md:29` — .NET SDK 10.0; пути нейтральные, работа идёт от корня `rental-app/`; секретов нет. Версии xUnit в тексте не названы — их задаёт шаблон, поэтому не 5 |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| minor | `course/chapter-01/practice-01.md:552-575` | В шаге 6 блок ожидаемого вывода содержит `exit=0`, но первая команда (строка 570) не содержит `; echo "exit=$?"`. При буквальном выполнении студент увидит только `OK 659.67`, а не две строки. | Добавить `; echo "exit=$?"` к первой команде либо убрать `exit=0` из блока и оставить код 0 только в прозе. | `docs/student-run-1-p1.md:55-81`; команды шага 6 |
| minor | `course/chapter-01/practice-01.md:634-666` | `check-variants.sh` создаётся через `cat >` (режим 644) и имеет shebang, но текст нигде не ставит бит исполнения и запускает скрипт только как `bash check-variants.sh`. Прямой запуск `./check-variants.sh` даст `Permission denied`. | Добавить `chmod +x check-variants.sh` либо явно сказать, что скрипт запускается только через `bash`. | `docs/student-run-1-p1.md:83-101` |
| minor | `course/chapter-01/practice-01.md:220-235` | Флаги `NumberStyles.AllowLeadingSign` и `NumberStyles.AllowDecimalPoint` используются в готовом коде, но не объяснены в «Теоретической части»: студент должен сам догадаться, что без `AllowDecimalPoint` точка не разбирается. | Добавить одно предложение в «Теоретическую часть» или комментарий у первого использования. | `docs/student-run-1-p1.md:109-115` |
| minor | `.opencode/agents/methodist-agent.md:15-17` | Конфиг методиста запрещает shell вне allowlist, поэтому обязательный по рубрике `dotnet test` не запускается: `dotnet test solutions/practice-01/RentalCalc.slnx --nologo` вернул `permission.rejected`. Независимая проверка эталона методистом невоспроизводима. | Добавить `dotnet test *` в allowlist методиста или обёртку-скрипт, разрешённую конфигом. | прогон `dotnet test ...` → `permission denied: shell` |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/check_materials.py .` | 0 | ошибок нет, 1 предупреждение: презентация к `lecture-01.md` ещё не написана (к практике не относится) |
| `python3 scripts/exec_examples.py . --only course/chapter-01/practice-01.md` | 0 | 1 файл, ошибок 0, предупреждений 0 |
| `dotnet test solutions/practice-01/RentalCalc.slnx --nologo` | — | не выполнен: `permission.rejected`; тесты подтверждены прогоном `student-agent` — 51 пройден |
| `python3 scripts/pipeline.py sha course/chapter-01/practice-01.md` | 0 | `sha256:c469e02ab8eec9d1f33a0314bee2244f4d98d2e1f2e7fdf5b3995bba751a7047`, совпадает с `object_sha` в отчёте студента |

**Можно ли отдавать преподавателю:** да
