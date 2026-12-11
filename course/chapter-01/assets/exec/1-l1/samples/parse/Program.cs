using System.Globalization;

int parsed = int.Parse("42");
Console.WriteLine(parsed + 1);
Console.WriteLine(Convert.ToInt32("42") + 1);

bool ok = int.TryParse("сорок", out int value);
Console.WriteLine($"{ok} {value}");

double dot = double.Parse("3.14", CultureInfo.InvariantCulture);
Console.WriteLine(dot.ToString(CultureInfo.InvariantCulture));

double comma = double.Parse("3,14", CultureInfo.GetCultureInfo("ru-RU"));
Console.WriteLine(comma.ToString(CultureInfo.GetCultureInfo("ru-RU")));

try
{
    double.Parse("3,14", NumberStyles.Float, CultureInfo.InvariantCulture);
}
catch (FormatException)
{
    Console.WriteLine("FormatException: разделитель не тот");
}
