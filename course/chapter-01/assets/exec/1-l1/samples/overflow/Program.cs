int max = int.MaxValue;
Console.WriteLine(max);
Console.WriteLine(max + 1);

try
{
    int wrapped = checked(max + 1);
    Console.WriteLine(wrapped);
}
catch (OverflowException)
{
    Console.WriteLine("OverflowException: переполнение замечено");
}

int stock = 2_000_000_000;
Console.WriteLine(stock * 2);

long safe = (long)stock * 2;
Console.WriteLine(safe);

try
{
    int.Parse("9999999999");
}
catch (OverflowException)
{
    Console.WriteLine("int.Parse: число не помещается в int");
}
