int x = 10;
int y = x;
y = 20;
Console.WriteLine($"{x} {y}");

int[] first = { 1, 2, 3 };
int[] second = first;
second[0] = 99;
Console.WriteLine(first[0]);

int number = 42;
object boxed = number;
number = 43;
Console.WriteLine($"{boxed} {number}");

string name = "кот";
string alias = name;
alias += "!";
Console.WriteLine(name);
