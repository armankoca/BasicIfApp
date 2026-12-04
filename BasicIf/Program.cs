bool isComplete = false;
if (isComplete)
{
    Console.WriteLine("The task is complete.");
}
else
{
    Console.WriteLine("The task is not complete.");
}

// Taking unexpected input into consideration.
Console.Write("Please enter your name: ");
string? name = Console.ReadLine();
if (string.IsNullOrEmpty(name))
{
    Console.WriteLine("You didn't enter a valid name.");
}
else if (name.ToLower() == "arman")
{
    Console.WriteLine($"Hello, {name}!");
}
else
{
    Console.WriteLine($"Nice to meet you, {name}!");
}