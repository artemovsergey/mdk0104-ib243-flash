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

    public static int AddDays(int first, int second)
    {
        return checked(first + second);
    }
}
