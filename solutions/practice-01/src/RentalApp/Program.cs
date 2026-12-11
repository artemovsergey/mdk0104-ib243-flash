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
