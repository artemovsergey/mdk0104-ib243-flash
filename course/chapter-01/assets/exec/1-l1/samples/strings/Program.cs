string group = "ИБ-243";
Console.WriteLine(group.Length);

string literal = "hello";
string folded = "h" + "ello";
Console.WriteLine(literal == folded);
Console.WriteLine(object.ReferenceEquals(literal, folded));

string runtime = "h";
runtime += "ello";
Console.WriteLine(object.ReferenceEquals(literal, runtime));

string text = "кот";
string upper = text.ToUpperInvariant();
Console.WriteLine(text);
Console.WriteLine(upper);
Console.WriteLine(object.ReferenceEquals(text, upper));

char letter = 'Я';
Console.WriteLine($"{(int)letter} {char.IsLetter(letter)}");
