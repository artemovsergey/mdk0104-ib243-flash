using System.Globalization;

namespace RentalCalc;

public static class RentalCalculator
{
    public const int MaxDays = 365;

    // TODO: разобрать число суток и проверить диапазон 1..MaxDays.
    public static bool TryParseDays(string? text, out int days)
    {
        days = 0;
        return false;
    }

    // TODO: разобрать неотрицательный тариф.
    public static bool TryParseRate(string? text, out decimal rate)
    {
        rate = 0m;
        return false;
    }

    // TODO: вернуть надбавку 0..100 или null, если ввода нет.
    public static decimal? ParseSurcharge(string? text) => null;

    // TODO: посчитать стоимость с надбавкой и округлить до копеек.
    public static decimal CalculateFee(
        int days, decimal dailyRate, decimal surchargePercent) => 0m;

    // TODO: вернуть строку с двумя знаками после точки.
    public static string FormatFee(decimal fee) => fee.ToString();

    // TODO: сложить сутки с проверкой переполнения.
    public static int AddDays(int first, int second) => first + second;
}
