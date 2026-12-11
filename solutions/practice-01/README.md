# Эталон практики 1-p1

Эталонное решение практической работы «Работа с типами данных и
преобразованиями». Проверяет разбор строк, денежные вычисления в `decimal`,
nullable-надбавку и защиту от переполнения.

## Состав

```text
practice-01/
├─ RentalCalc.slnx
├─ src/
│  ├─ RentalCalc/            библиотека расчётов
│  └─ RentalApp/             консольное приложение
├─ tests/
│  └─ RentalCalc.Tests/      51 приёмочный тест
├─ starter/
│  └─ RentalCalc/            стартовый код с TODO
└─ check-variants.sh         прогон пятнадцати наборов
```

## Контракт

Класс `RentalCalc.RentalCalculator`:

| Метод | Назначение |
|---|---|
| `TryParseDays(string?, out int)` | целое от 1 до 365 |
| `TryParseRate(string?, out decimal)` | неотрицательный тариф |
| `ParseSurcharge(string?)` | `0..100` или `null` |
| `CalculateFee(int, decimal, decimal)` | стоимость с надбавкой, округление до копеек |
| `AddDays(int, int)` | сложение с `checked` |
| `FormatFee(decimal)` | строка с двумя знаками после точки |

Приложение `RentalApp` принимает три аргумента: сутки, тариф, надбавку.
Успех — `OK <стоимость>` и код 0. Ошибка ввода — `ERR days`, `ERR rate`
или `ERR surcharge` и код 2. Неверное число аргументов — `ERR args`
и код 3.

## Команды

```bash
dotnet test RentalCalc.slnx --nologo
dotnet run --project src/RentalApp -- 3 199.90 10
bash check-variants.sh
```

Ожидаемый результат:

```text
Passed! - Failed: 0, Passed: 51, Skipped: 0, Total: 51
OK 659.67
```

`check-variants.sh` печатает пятнадцать строк `OK` и завершается кодом 0.

## Красный прогон на стартовом коде

Скопируйте стартовую реализацию поверх рабочей:

```bash
cp starter/RentalCalc/RentalCalculator.cs \
  src/RentalCalc/RentalCalculator.cs
dotnet test RentalCalc.slnx --nologo
```

Ожидаемый результат: `Failed: 34, Passed: 17, Total: 51`. Часть тестов на
неверный ввод проходит на заглушках, поэтому красными становятся не все 51.
Верните эталонную реализацию из системы контроля версий после проверки.

## Проверка вариантов

`check-variants.sh` содержит те же пятнадцать наборов, что и таблица
вариантов в практике, и сравнивает вывод приложения с ожидаемым. Скрипт
запускается после `dotnet build`, потому что использует `--no-build`.
