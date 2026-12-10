Console.WriteLine($"int: {sizeof(int)} байта, {int.MinValue}..{int.MaxValue}");
Console.WriteLine($"long: {sizeof(long)} байт");
Console.WriteLine($"от {long.MinValue} до {long.MaxValue}");
Console.WriteLine($"byte: {sizeof(byte)} байт, 0..{byte.MaxValue}");
Console.WriteLine($"char: {sizeof(char)} байта, от 0 до {(int)char.MaxValue}");
Console.WriteLine($"bool: {sizeof(bool)} байт");
Console.WriteLine($"double: {sizeof(double)} байт");
Console.WriteLine($"decimal: {sizeof(decimal)} байт");

Console.WriteLine(default(int));
Console.WriteLine(default(bool));
Console.WriteLine(default(char) == '\0');
Console.WriteLine(default(double));
