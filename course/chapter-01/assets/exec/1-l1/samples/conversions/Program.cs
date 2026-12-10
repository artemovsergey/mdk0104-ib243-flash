int count = 5;
long wide = count;
Console.WriteLine(wide);

double distance = 3.9;
int truncated = (int)distance;
Console.WriteLine(truncated);
Console.WriteLine((int)-3.9);

Console.WriteLine(Convert.ToInt32(2.5));
Console.WriteLine(Convert.ToInt32(3.5));

int big = 300;
byte wrapped = unchecked((byte)big);
Console.WriteLine(wrapped);

try
{
    byte strict = checked((byte)big);
    Console.WriteLine(strict);
}
catch (OverflowException)
{
    Console.WriteLine("OverflowException: 300 не влезает в byte");
}
