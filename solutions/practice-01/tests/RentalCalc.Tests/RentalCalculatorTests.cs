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
}
