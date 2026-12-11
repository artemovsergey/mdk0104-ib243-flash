---
id: 1-p1
kind: practice
number: 2
title: Работа с типами данных и преобразованиями
hours: 2
prerequisites:
- 1-l1
outcomes:
- ПК 1.2
- ОК 2
sources:
- csharp-numeric-conversions
- csharp-checked
- csharp-floating-point-types
- csharp-string-to-number
- dotnet-math-round
file: course/chapter-01/practice-01.md
planned: false
---

# Практическая работа 1. Работа с типами данных и преобразованиями

**Тема:** разбор строк, денежные вычисления, nullable-значения и защита от
переполнения в C#.  
**Аудитория:** группа ИБ-243, специальность 09.02.07.  
**Время:** 2 часа.  
**Номер занятия:** 2. **Номер практической работы:** 1.  
**Среда:** .NET SDK 10.0, терминал.  
**Пререквизиты:** [лекция 1 «Основы C# и .NET, типы данных»](lecture-01.md).

## Цель работы

Собрать консольное приложение для расчёта стоимости аренды оборудования и
библиотеку расчётов к нему. Научиться отличать разбор строки от
преобразования типа, считать деньги в `decimal`, представлять отсутствующую
надбавку через `decimal?` и обнаруживать переполнение через `checked`.
Результат проверяется xUnit-тестами и кодами возврата консольного
приложения.

## Что должно получиться

К концу занятия в каталоге `rental-app/` лежит решение `RentalCalc.slnx`
из трёх проектов и скрипт проверки `check-variants.sh`:

- `src/RentalCalc` — библиотека с классом `RentalCalculator`;
- `src/RentalApp` — консольное приложение с контрактом `OK`/`ERR`;
- `tests/RentalCalc.Tests` — приёмочные тесты;
- `check-variants.sh` — прогон пятнадцати наборов данных.

Команда `dotnet test RentalCalc.slnx --nologo` показывает 51 пройденный
тест, а консольное приложение возвращает код 0 при корректном вводе и коды
2 или 3 при ошибке.

## Теоретическая часть

В лекции разобраны пять инструментов, на которых держится эта работа.
`int.TryParse` и `decimal.TryParse` не выбрасывают исключение, а возвращают
`bool` и записывают результат в параметр `out`: это позволяет отличить
неверный ввод от нулевого значения. Деньги считаются в `decimal`, потому что
`double` хранит двоичную дробь и накапливает ошибку округления. `Math.Round`
по умолчанию использует банковское округление `ToEven`, поэтому для чеков
явно указывают `MidpointRounding.AwayFromZero`. Наконец, `checked` превращает
тихое переполнение в `OverflowException`, а `decimal?` отличает надбавку
«0 процентов» от надбавки «не указана».

`ToEven` округляет половину к ближайшему чётному: `10.005` превращается в
`10.00`, а не в `10.01`. У `double` та же десятичная дробь хранится
приближённо: `0.1 + 0.2` даёт `0.30000000000000004`, поэтому деньги в нём не
считают. Тесты написаны на xUnit: `[Fact]` — один тест, `[Theory]` с
`[InlineData]` — один метод с несколькими наборами, `Assert.*` сравнивает
фактическое значение с ожидаемым.

Подробный разбор типов, преобразований и `checked` — в
[лекции 1](lecture-01.md), разделы 3–6.

## Пошаговая реализация

### Шаг 1. Создайте решение и три проекта

**Зачем:** разделить библиотеку расчётов, консольный интерфейс и тесты.
Библиотеку можно будет подключить к другому приложению, не копируя код.

**Выполните:**

```bash
mkdir rental-app
cd rental-app
dotnet new sln -n RentalCalc
dotnet new classlib -n RentalCalc -o src/RentalCalc -f net10.0 --no-restore
dotnet new console -n RentalApp -o src/RentalApp -f net10.0 --no-restore
dotnet new xunit -n RentalCalc.Tests \
  -o tests/RentalCalc.Tests -f net10.0 --no-restore
dotnet sln add src/RentalCalc/RentalCalc.csproj \
  src/RentalApp/RentalApp.csproj \
  tests/RentalCalc.Tests/RentalCalc.Tests.csproj
dotnet add src/RentalApp/RentalApp.csproj \
  reference src/RentalCalc/RentalCalc.csproj
dotnet add tests/RentalCalc.Tests/RentalCalc.Tests.csproj \
  reference src/RentalCalc/RentalCalc.csproj
rm src/RentalCalc/Class1.cs
dotnet build RentalCalc.slnx --nologo -v q
```

**Ожидаемый вывод:**

```text
The template "Solution File" was created successfully.
The template "Class Library" was created successfully.
The template "Console App" was created successfully.
The template "xUnit Test Project" was created successfully.
Project `src/RentalCalc/RentalCalc.csproj` added to the solution.
Project `src/RentalApp/RentalApp.csproj` added to the solution.
Project `tests/RentalCalc.Tests/RentalCalc.Tests.csproj` added to the
solution.
Reference `..\RentalCalc\RentalCalc.csproj` added to the project.
Reference `..\..\src\RentalCalc\RentalCalc.csproj` added to the project.
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Шаблоны печатают сообщение и пустую строку, поэтому в выводе между
строками есть пробелы. Строка `Time Elapsed` зависит от машины и здесь
опущена. Строка о добавлении проекта тестов перенесена по границе страницы.

**Проверка:** команда `dotnet build` завершилась кодом 0, в каталоге
`tests/RentalCalc.Tests` есть файл `UnitTest1.cs`, а в `src/RentalCalc` не
осталось `Class1.cs`. Файл `UnitTest1.cs` пока оставьте: его заменит файл
тестов на следующем шаге.

**Скриншот:** ![Создание решения и трёх проектов](assets/screenshots/1-p1/step01-projects.png) —
фактический прогон создания решения, проектов, ссылок и сборки.

**Если пошло не так:** в .NET 10 команда `dotnet new sln` создаёт
`RentalCalc.slnx`, а не `RentalCalc.sln`. Если вы указали старое имя файла,
`dotnet build` не найдёт решение. Проверьте имя командой `ls`.

### Шаг 2. Разберите сутки и тариф без исключений

**Зачем:** пользователь вводит строки, а не числа. `Parse` на неверной строке
завершает программу исключением, `TryParse` возвращает `false`, и приложение
само решает, что показать.

**Выполните:** удалите `tests/RentalCalc.Tests/UnitTest1.cs` и создайте файл
`tests/RentalCalc.Tests/RentalCalculatorTests.cs`:

```csharp
using System.Globalization;
using RentalCalc;

namespace RentalCalc.Tests;

public class RentalCalculatorTests
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [Theory]
    [InlineData("1", 1)]
    [InlineData("30", 30)]
    [InlineData("365", 365)]
    public void TryParseDays_accepts_valid(string text, int expected)
    {
        bool ok = RentalCalculator.TryParseDays(text, out int actual);

        Assert.True(ok);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("366")]
    [InlineData("-5")]
    [InlineData("1.5")]
    [InlineData("много")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParseDays_rejects_invalid(string? text)
    {
        Assert.False(RentalCalculator.TryParseDays(text, out _));
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("199.90", "199.90")]
    [InlineData("1250.5", "1250.5")]
    public void TryParseRate_accepts_valid(string text, string expected)
    {
        bool ok = RentalCalculator.TryParseRate(text, out decimal actual);

        Assert.True(ok);
        Assert.Equal(decimal.Parse(expected, Inv), actual);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("1,5")]
    [InlineData("abc")]
    [InlineData("")]
    public void TryParseRate_rejects_invalid(string text)
    {
        Assert.False(RentalCalculator.TryParseRate(text, out _));
    }
}
```

Теперь создайте `src/RentalCalc/RentalCalculator.cs`:

```csharp
using System.Globalization;

namespace RentalCalc;

public static class RentalCalculator
{
    public const int MaxDays = 365;

    public static bool TryParseDays(string? text, out int days)
    {
        bool parsed = int.TryParse(
            text,
            NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out days);

        return parsed && days is >= 1 and <= MaxDays;
    }

    public static bool TryParseRate(string? text, out decimal rate)
    {
        bool parsed = decimal.TryParse(
            text,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out rate);

        return parsed && rate >= 0m;
    }
}
```

**Ожидаемый вывод:**

```text
Passed! - Failed: 0, Passed: 17, Skipped: 0, Total: 17
```

В блоках вывода `dotnet test` несколько пробелов между колонками сжаты до
одного, чтобы строки помещались на странице. Перед строкой `Passed!`
печатаются `Test run for ...` и `A total of 1 test files ...`, а после неё
имя сборки; эти строки зависят от машины и версии SDK. Сверяйте строку
`Passed!` и счётчики, а не весь блок.

**Проверка:** запустите тесты только по разбору:

```bash
dotnet test tests/RentalCalc.Tests/RentalCalc.Tests.csproj \
  --nologo -v q --filter "FullyQualifiedName~TryParse"
```

Счётчик `Passed` равен 17. Фильтр `FullyQualifiedName~TryParse` выбирает
тесты, в полном имени которых встречается `TryParse`: знак `~` означает
подстроку. Число миллисекунд зависит от машины, остальные поля совпадают.

**Скриншот:** ![Разбор суток и тарифа, 17 тестов](assets/screenshots/1-p1/step02-parse.png) —
фактический прогон с `Passed: 17`.

**Если пошло не так:** тариф `1,5` не проходит, потому что разбор идёт с
`CultureInfo.InvariantCulture`, где десятичный разделитель — точка. Запятая
в этой работе считается ошибкой ввода: так расчёт не зависит от языка
системы. Верхняя граница `365` включается, а `366` — нет: проверьте условие
`days <= MaxDays`.

### Шаг 3. Посчитайте стоимость с надбавкой и округлите до копеек

**Зачем:** итог аренды — денежная величина. Ошибка в округлении на копейку
в одном заказе превращается в расхождение в отчёте за месяц.

**Выполните:** добавьте в класс `RentalCalculatorTests` три метода тестов:

```csharp
    [Theory]
    [InlineData(3, "199.90", "10", "659.67")]
    [InlineData(1, "10.005", "0", "10.01")]
    [InlineData(2, "100", "50", "300.00")]
    public void CalculateFee_applies_surcharge_and_rounds(
        int days, string rate, string surcharge, string expected)
    {
        decimal fee = RentalCalculator.CalculateFee(
            days,
            decimal.Parse(rate, Inv),
            decimal.Parse(surcharge, Inv));

        Assert.Equal(decimal.Parse(expected, Inv), fee);
    }

    [Theory]
    [InlineData(0, "10", "0")]
    [InlineData(366, "10", "0")]
    [InlineData(1, "-1", "0")]
    [InlineData(1, "10", "101")]
    public void CalculateFee_rejects_out_of_range(
        int days, string rate, string surcharge)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RentalCalculator.CalculateFee(
                days,
                decimal.Parse(rate, Inv),
                decimal.Parse(surcharge, Inv)));
    }

    [Theory]
    [InlineData("1234.5", "1234.50")]
    [InlineData("0", "0.00")]
    public void FormatFee_uses_two_decimals(string value, string expected)
    {
        Assert.Equal(
            expected,
            RentalCalculator.FormatFee(decimal.Parse(value, Inv)));
    }
```

Добавьте в `RentalCalculator` методы расчёта и форматирования:

```csharp
    public static decimal CalculateFee(
        int days, decimal dailyRate, decimal surchargePercent)
    {
        if (days is < 1 or > MaxDays)
        {
            throw new ArgumentOutOfRangeException(nameof(days));
        }

        if (dailyRate < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(dailyRate));
        }

        if (surchargePercent is < 0m or > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(surchargePercent));
        }

        decimal baseFee = days * dailyRate;
        decimal fee = baseFee * (100m + surchargePercent) / 100m;

        return Math.Round(fee, 2, MidpointRounding.AwayFromZero);
    }

    public static string FormatFee(decimal fee)
    {
        return fee.ToString("0.00", CultureInfo.InvariantCulture);
    }
```

**Ожидаемый вывод:**

```text
Passed! - Failed: 0, Passed: 9, Skipped: 0, Total: 9
```

**Проверка:** запустите тесты расчёта и формата:

```bash
dotnet test tests/RentalCalc.Tests/RentalCalc.Tests.csproj \
  --nologo -v q \
  --filter "FullyQualifiedName~CalculateFee|FullyQualifiedName~FormatFee"
```

Счётчик `Passed` равен 9: семь проверок `CalculateFee` и две
`FormatFee`.

**Скриншот:** ![Расчёт стоимости и формат, 9 тестов](assets/screenshots/1-p1/step03-fee.png) —
фактический прогон с `Passed: 9`.

**Если пошло не так:** если `1 × 10.005` даёт `10.00`, вы оставили округление
по умолчанию. `Math.Round(10.005m, 2)` использует `ToEven` и округляет к
чётному; нужен третий аргумент `MidpointRounding.AwayFromZero`. Если
тест падает с `ArgumentOutOfRangeException` на корректных данных, проверьте
порядок условий: границы включают `1` и `365`, а надбавка — `0` и `100`.

### Шаг 4. Отделите отсутствующую надбавку от нулевой

**Зачем:** надбавка `0` — это решение арендодателя, а `null` — отсутствие
данных. Если вернуть `0` в обоих случаях, программа не сможет сообщить об
ошибке ввода и молча посчитает заказ без надбавки.

**Выполните:** добавьте в `RentalCalculatorTests` восемь проверок надбавки:

```csharp
    [Theory]
    [InlineData("0", "0")]
    [InlineData("12.5", "12.5")]
    [InlineData("100", "100")]
    public void ParseSurcharge_returns_value(string text, string expected)
    {
        Assert.Equal(
            decimal.Parse(expected, Inv),
            RentalCalculator.ParseSurcharge(text));
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("100.01")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    public void ParseSurcharge_returns_null_for_invalid(string? text)
    {
        Assert.Null(RentalCalculator.ParseSurcharge(text));
    }
```

Добавьте метод в `RentalCalculator`:

```csharp
    public static decimal? ParseSurcharge(string? text)
    {
        bool parsed = decimal.TryParse(
            text,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal surcharge);

        if (!parsed || surcharge < 0m || surcharge > 100m)
        {
            return null;
        }

        return surcharge;
    }
```

**Ожидаемый вывод:**

```text
Passed! - Failed: 0, Passed: 8, Skipped: 0, Total: 8
```

**Проверка:** запустите тесты надбавки:

```bash
dotnet test tests/RentalCalc.Tests/RentalCalc.Tests.csproj \
  --nologo -v q --filter "FullyQualifiedName~ParseSurcharge"
```

Счётчик `Passed` равен 8.

**Скриншот:** ![Разбор надбавки, 8 тестов](assets/screenshots/1-p1/step04-surcharge.png) —
фактический прогон с `Passed: 8`.

**Если пошло не так:** `Assert.Null` падает, если метод возвращает `0m`:
`0m` — значимый тип, он никогда не равен `null`. Возвращайте `decimal?` и
`null` в ветке ошибки. Если `100.01` проходит, проверьте верхнюю границу:
она включает ровно `100`.

### Шаг 5. Защитите сложение суток от переполнения

**Зачем:** `int` хранит примерно два миллиарда. При сложении двух больших
чисел результат молча «заворачивается», и заказ получает отрицательный срок.
`checked` превращает это в исключение, которое видно в тестах.

**Выполните:** добавьте два теста:

```csharp
    [Fact]
    public void AddDays_sums_values()
    {
        Assert.Equal(45, RentalCalculator.AddDays(30, 15));
    }

    [Fact]
    public void AddDays_throws_on_overflow()
    {
        Assert.Throws<OverflowException>(() =>
            RentalCalculator.AddDays(int.MaxValue, 1));
    }
```

Добавьте метод:

```csharp
    public static int AddDays(int first, int second)
    {
        return checked(first + second);
    }
```

**Ожидаемый вывод:**

```text
Passed! - Failed: 0, Passed: 2, Skipped: 0, Total: 2
```

**Проверка:** запустите тесты сложения:

```bash
dotnet test tests/RentalCalc.Tests/RentalCalc.Tests.csproj \
  --nologo -v q --filter "FullyQualifiedName~AddDays"
```

Счётчик `Passed` равен 2.

**Скриншот:** ![Сложение суток с проверкой переполнения, 2 теста](assets/screenshots/1-p1/step05-checked.png) —
фактический прогон с `Passed: 2`.

**Если пошло не так:** без `checked` второй тест падает на `Assert.Throws`:
исключения нет, а сумма равна `int.MinValue`. Не ловите `OverflowException`
внутри метода: по контракту ошибка должна дойти до вызывающего кода.

### Шаг 6. Соберите консольный контракт

**Зачем:** тесты проверяют методы, но пользователь запускает программу.
Коды возврата позволяют скрипту отличить успешный расчёт от неверного ввода
без разбора текста.

**Выполните:** замените `src/RentalApp/Program.cs`:

```csharp
using RentalCalc;

if (args.Length != 3)
{
    Console.WriteLine("ERR args");
    return 3;
}

if (!RentalCalculator.TryParseDays(args[0], out int days))
{
    Console.WriteLine("ERR days");
    return 2;
}

if (!RentalCalculator.TryParseRate(args[1], out decimal rate))
{
    Console.WriteLine("ERR rate");
    return 2;
}

decimal? surcharge = RentalCalculator.ParseSurcharge(args[2]);
if (surcharge is null)
{
    Console.WriteLine("ERR surcharge");
    return 2;
}

decimal fee = RentalCalculator.CalculateFee(days, rate, surcharge.Value);
Console.WriteLine($"OK {RentalCalculator.FormatFee(fee)}");
return 0;
```

**Ожидаемый вывод:**

```text
OK 659.67
exit=0
ERR days
exit=2
ERR rate
exit=2
ERR surcharge
exit=2
ERR args
exit=3
```

**Проверка:** выполните пять запусков и сравните текст и коды возврата:

```bash
dotnet run --project src/RentalApp -- 3 199.90 10
dotnet run --project src/RentalApp -- 0 10 0; echo "exit=$?"
dotnet run --project src/RentalApp -- 2 abc 0; echo "exit=$?"
dotnet run --project src/RentalApp -- 2 10 101; echo "exit=$?"
dotnet run --project src/RentalApp --; echo "exit=$?"
```

Первый запуск печатает `OK 659.67` и завершается кодом 0. Три запуска с
неверными аргументами печатают `ERR` и `exit=2`. Запуск без аргументов
печатает `ERR args` и `exit=3`.

**Скриншот:** ![Консольный контракт и коды возврата](assets/screenshots/1-p1/step06-console.png) —
фактический прогон пяти команд с сообщениями и кодами возврата.

**Если пошло не так:** `dotnet run` возвращает код 1, если не собрался
проект. Сначала выполните `dotnet build`. Если `exit=0` при неверном вводе,
проверьте, что `return` стоит после каждого `Console.WriteLine`, а не только
в конце файла.

### Шаг 7. Прогоните полный набор и пятнадцать наборов данных

**Зачем:** отдельные фильтры не видят конфликтов между методами. Полный
прогон проверяет весь контракт, а скрипт — пятнадцать вариантов задания,
чтобы расчёт не зависел от одного удачного примера.

**Выполните:** добавьте в `RentalCalculatorTests` последний тест с пятнадцатью
наборами:

```csharp
    [Theory]
    [InlineData("4", "250.00", "5", "1050.00")]
    [InlineData("2", "4500.00", "5", "9450.00")]
    [InlineData("12", "45.50", "0", "546.00")]
    [InlineData("7", "89.99", "15", "724.42")]
    [InlineData("1", "12999.99", "20", "15599.99")]
    [InlineData("4", "1250.50", "12.5", "5627.25")]
    [InlineData("5", "640.00", "7", "3424.00")]
    [InlineData("25", "380.40", "10", "10461.00")]
    [InlineData("9", "275.00", "0", "2475.00")]
    [InlineData("3", "99.99", "33", "398.96")]
    [InlineData("2", "3499.00", "25", "8747.50")]
    [InlineData("6", "780.25", "15", "5383.73")]
    [InlineData("10", "59.90", "5", "628.95")]
    [InlineData("1", "24999.00", "30", "32498.70")]
    [InlineData("8", "420.75", "20", "4039.20")]
    public void Variant_fixture_matches_contract(
        string daysText, string rateText,
        string surchargeText, string expected)
    {
        Assert.True(RentalCalculator.TryParseDays(
            daysText, out int days));
        Assert.True(RentalCalculator.TryParseRate(
            rateText, out decimal rate));

        decimal? surcharge = RentalCalculator.ParseSurcharge(surchargeText);
        Assert.NotNull(surcharge);

        decimal fee = RentalCalculator.CalculateFee(
            days, rate, surcharge.Value);

        Assert.Equal(expected, RentalCalculator.FormatFee(fee));
    }
```

Создайте в корне `rental-app/` файл `check-variants.sh`:

```bash
#!/usr/bin/env bash
set -euo pipefail

while read -r days rate surcharge expected; do
    actual=$(dotnet run --project src/RentalApp --no-build -- \
        "$days" "$rate" "$surcharge")
    if [ "$actual" != "OK $expected" ]; then
        echo "FAIL $days $rate $surcharge: $actual"
        exit 1
    fi
    printf '%-3s %-9s %-4s -> %s\n' \
        "$days" "$rate" "$surcharge" "$actual"
done <<'DATA'
4 250.00 5 1050.00
2 4500.00 5 9450.00
12 45.50 0 546.00
7 89.99 15 724.42
1 12999.99 20 15599.99
4 1250.50 12.5 5627.25
5 640.00 7 3424.00
25 380.40 10 10461.00
9 275.00 0 2475.00
3 99.99 33 398.96
2 3499.00 25 8747.50
6 780.25 15 5383.73
10 59.90 5 628.95
1 24999.00 30 32498.70
8 420.75 20 4039.20
DATA
```

**Ожидаемый вывод:**

```text
Passed! - Failed: 0, Passed: 51, Skipped: 0, Total: 51
4   250.00    5    -> OK 1050.00
2   4500.00   5    -> OK 9450.00
12  45.50     0    -> OK 546.00
7   89.99     15   -> OK 724.42
1   12999.99  20   -> OK 15599.99
4   1250.50   12.5 -> OK 5627.25
5   640.00    7    -> OK 3424.00
25  380.40    10   -> OK 10461.00
9   275.00    0    -> OK 2475.00
3   99.99     33   -> OK 398.96
2   3499.00   25   -> OK 8747.50
6   780.25    15   -> OK 5383.73
10  59.90     5    -> OK 628.95
1   24999.00  30   -> OK 32498.70
8   420.75    20   -> OK 4039.20
```

**Проверка:** выполните полный прогон и скрипт:

```bash
dotnet build RentalCalc.slnx --nologo -v q
dotnet test RentalCalc.slnx --nologo -v q
bash check-variants.sh
```

Сборка нужна скрипту: он запускает приложение с `--no-build`. Все 51 тест
зелёные, скрипт печатает пятнадцать строк `OK` и завершается кодом 0.

**Скриншот:** ![Полный прогон и пятнадцать наборов](assets/screenshots/1-p1/step07-full.png) —
фактический прогон полного набора и всех пятнадцати наборов данных.

**Если пошло не так:** `check-variants.sh` использует `--no-build`, поэтому
сначала должен пройти `dotnet build`. Если одна строка расходится,
сравните её с таблицей вариантов ниже: ввод и ожидаемый итог должны
совпадать до копейки.

### Шаг 8. Оформите репозиторий и README

**Зачем:** преподаватель проверяет работу по репозиторию, а не по папке на
рабочем столе. `.gitignore` не даёт попасть в историю каталогам сборки, а
README фиксирует команды запуска и ответы на контрольные вопросы.

**Выполните:** в каталоге `rental-app/`:

```bash
git init -b main
printf 'bin/\nobj/\n' > .gitignore
cat > README.md <<'EOF'
# Расчёт аренды

## Команды

dotnet build RentalCalc.slnx
dotnet test RentalCalc.slnx --nologo
dotnet run --project src/RentalApp -- 3 199.90 10
EOF
git add .
git status --short
```

**Ожидаемый вывод:**

```text
A  .gitignore
A  README.md
A  RentalCalc.slnx
A  check-variants.sh
A  src/RentalApp/Program.cs
A  src/RentalApp/RentalApp.csproj
A  src/RentalCalc/RentalCalc.csproj
A  src/RentalCalc/RentalCalculator.cs
A  tests/RentalCalc.Tests/RentalCalc.Tests.csproj
A  tests/RentalCalc.Tests/RentalCalculatorTests.cs
```

Команда `git init` печатает путь к созданному каталогу `.git`, в списке
`git status` его нет.

**Проверка:** в выводе `git status --short` нет строк с `bin/` и `obj/`.
Команда `cat README.md` показывает три команды запуска. Допишите в README
раздел «Контрольные вопросы» и ответы на шесть вопросов списком 1–6, затем
выполните `git add README.md`: статус снова станет `A  README.md`.

**Скриншот:** ![Репозиторий, .gitignore и README](assets/screenshots/1-p1/step08-repo.png) —
фактический прогон инициализации репозитория и списка файлов после `git add`.

**Если пошло не так:** сообщение `fatal: not a git repository` означает, что
команда выполнена вне `rental-app/`. Если в `git status` появились `bin/` или
`obj/`, проверьте имя файла `.gitignore` и правило `bin/` без ведущего
слеша: оно действует на все каталоги проекта.

## Варианты заданий

Номер варианта соответствует бригаде. Ввод — три аргумента командной
строки: сутки, тариф за сутки, надбавка в процентах. Ожидаемый вывод — то,
что печатает `RentalApp` при корректном вводе.

| № | Ввод: сутки тариф надбавка | Ожидаемый вывод | Предметная область | Что дополнительно проверить |
|---|---|---|---|---|
| 1 | 4 250.00 5 | OK 1050.00 | Генератор | Надбавка 5 процентов, ровный итог |
| 2 | 2 4500.00 5 | OK 9450.00 | Микроавтобус | Нулевые копейки в итоге |
| 3 | 12 45.50 0 | OK 546.00 | Складские тележки | Надбавка 0 не равна отсутствию надбавки |
| 4 | 7 89.99 15 | OK 724.42 | Комплекты инструмента | Округление до копеек |
| 5 | 1 12999.99 20 | OK 15599.99 | Световое оборудование | Крупный тариф, надбавка 20 |
| 6 | 4 1250.50 12.5 | OK 5627.25 | Строительные леса | Дробная надбавка |
| 7 | 5 640.00 7 | OK 3424.00 | Тепловые пушки | Надбавка 7 процентов |
| 8 | 25 380.40 10 | OK 10461.00 | Павильоны | Большое число суток |
| 9 | 9 275.00 0 | OK 2475.00 | Проекторы | Надбавка 0 |
| 10 | 3 99.99 33 | OK 398.96 | Костюмы | Округление вниз |
| 11 | 2 3499.00 25 | OK 8747.50 | Звуковое оборудование | Итог с 50 копейками |
| 12 | 6 780.25 15 | OK 5383.73 | Сцены | Половина копейки округляется вверх |
| 13 | 10 59.90 5 | OK 628.95 | Палатки | Малый тариф |
| 14 | 1 24999.00 30 | OK 32498.70 | Кемпер | Максимальная надбавка варианта |
| 15 | 8 420.75 20 | OK 4039.20 | Велосипеды | Дробный тариф и надбавка |

Для каждого варианта дополнительно проверьте отказ: сутки `0`, тариф `abc`,
надбавка `101` и два аргумента вместо трёх. Программа должна напечатать
`ERR days`, `ERR rate`, `ERR surcharge` и `ERR args` соответственно.

## Критерии оценки

| Критерий | Баллы | Что проверяется |
|---|---|---|
| Сборка, структура и репозиторий | 10 | Три проекта, ссылки, `.gitignore`, README |
| Разбор суток и тарифа | 15 | `TryParse` без исключений, диапазон 1–365, тариф неотрицателен |
| Расчёт стоимости и округление | 20 | `decimal`, надбавка, `AwayFromZero`, формат `0.00` |
| Надбавка как nullable-значение | 10 | `decimal?`, `null` при ошибке, границы 0 и 100 |
| Защита от переполнения | 10 | `checked`, `OverflowException` на границе `int` |
| Консольный контракт и коды возврата | 15 | `OK`/`ERR`, коды 0, 2, 3 |
| Полный набор тестов | 10 | 51 тест зелёный |
| Пятнадцать наборов данных | 5 | `check-variants.sh` без расхождений |
| Ответы на контрольные вопросы | 5 | Точные определения и объяснение выбора типов |
| **Итого** | **100** | |

## Контрольные вопросы

1. Чем `int.Parse` отличается от `int.TryParse` и почему в этой работе
   выбран второй?
2. Почему тариф хранится в `decimal`, а не в `double`? Приведите пример
   ошибки `double` на десятичной дроби.
3. Что вернёт `Math.Round(10.005m, 2)` без третьего аргумента и почему?
   Как получить `10.01`?
4. Зачем надбавке тип `decimal?`, если `0` уже означает отсутствие надбавки?
5. Что произойдёт при `int.MaxValue + 1` без `checked` и с `checked`?
6. Почему при `CultureInfo.InvariantCulture` запятая не считается десятичным
   разделителем и как сделать разбор независимым от языка системы?

## Требования к репозиторию

- Каталог `rental-app/` с решением `RentalCalc.slnx` и тремя проектами.
- Исходники только в `src/` и `tests/`; каталоги `bin/` и `obj/` не
  коммитятся.
- `dotnet test RentalCalc.slnx --nologo` завершается кодом 0.
- `bash check-variants.sh` печатает пятнадцать строк `OK` и завершается
  кодом 0.
- `dotnet run --project src/RentalApp -- 3 199.90 10` печатает `OK 659.67`.
- В README репозитория указаны команды сборки, тестов и один пример запуска,
  а также ответы на шесть контрольных вопросов списком.
- Свои скриншоты прикладывать не нужно: проверка идёт по командам и выводу.

## Материалы

- [Лекция 1 «Основы C# и .NET, типы данных»](lecture-01.md).
- [Microsoft Learn: встроенные числовые преобразования C#](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/numeric-conversions).
- [Microsoft Learn: операторы checked и unchecked](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/checked-and-unchecked).
- [Microsoft Learn: типы с плавающей точкой C#](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types).
- [Microsoft Learn: преобразование строки в число](https://learn.microsoft.com/dotnet/csharp/programming-guide/types/how-to-convert-a-string-to-a-number).
- [Microsoft Learn: Math.Round](https://learn.microsoft.com/dotnet/api/system.math.round).
