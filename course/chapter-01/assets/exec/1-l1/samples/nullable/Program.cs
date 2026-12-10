int? count = null;
Console.WriteLine(count.HasValue);
Console.WriteLine(count.GetValueOrDefault());

count = 42;
Console.WriteLine(count.Value * 2);

int? bonus = null;
Console.WriteLine((bonus + 1) ?? 0);

string? name = null;
Console.WriteLine(name?.Length ?? -1);

string label = name ?? "без имени";
Console.WriteLine(label);

if (count is int value)
{
    Console.WriteLine(value + 1);
}

int? empty = null;
try
{
    Console.WriteLine(empty.Value);
}
catch (InvalidOperationException)
{
    Console.WriteLine("InvalidOperationException: значения нет");
}
