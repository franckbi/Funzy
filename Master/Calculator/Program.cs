using System.Globalization;

Console.WriteLine("Hello! Welcome to the calculator.");

do
{
    var first = ReadNumber("Input the first number: ");
    var second = ReadNumber("Input the second number: ");

    var operation = ReadOperation();
    var (verb, result) = operation switch
    {
        'A' => ("adding", first + second),
        'S' => ("subtracting", first - second),
        'M' => ("multiplying", first * second),
        'D' => ("dividing", second == 0 ? (decimal?)null : first / second),
        _ => throw new InvalidOperationException($"Unexpected operation '{operation}'.")
    };

    Console.WriteLine(result is null
        ? "Error: you can't divide by zero."
        : $"The result of {verb} {first} and {second} is: {result}");

    Console.WriteLine();
    Console.Write("Calculate again? (Y/N): ");
}
while (Console.ReadKey(intercept: true).Key == ConsoleKey.Y);

Console.WriteLine();
Console.WriteLine("Goodbye! Press any key to close.");
Console.ReadKey(intercept: true);

// ---- helpers ----

// Keeps asking until the user types a valid number (accepts decimals).
static decimal ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();

        if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out var number))
        {
            return number;
        }

        Console.WriteLine("That's not a valid number, please try again.");
    }
}

// Shows the menu and keeps asking until the user picks A, S, M or D (any case).
static char ReadOperation()
{
    var options = new Dictionary<char, string>
    {
        ['A'] = "[A]dd",
        ['S'] = "[S]ubtract",
        ['M'] = "[M]ultiply",
        ['D'] = "[D]ivide"
    };

    Console.WriteLine("What do you want to do with those numbers?");
    Console.WriteLine(string.Join("  ", options.Values));

    while (true)
    {
        var input = Console.ReadLine()?.Trim().ToUpperInvariant();

        if (input is { Length: 1 } && options.ContainsKey(input[0]))
        {
            return input[0];
        }

        Console.WriteLine("Invalid option, please choose A, S, M or D.");
    }
}
