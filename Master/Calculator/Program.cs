Console.WriteLine("Hello!");
Console.WriteLine("Input the first number: ");
var userInput1 = Console.ReadLine();
Console.WriteLine("Input the second number: ");
var userInput2 = Console.ReadLine();

Console.WriteLine("What do you want to do with the those numbers?");

var setOfOptions = new Dictionary<string, string>
{
    {"A", "[A]dd"},
    {"S", "[S]ubtract"},
    {"M", "[M]ultiply"},
    {"D", "[D]ivide"}
};

foreach (var option in setOfOptions)
{
    Console.WriteLine(option.Value);
};


var userinput3 = Console.ReadLine();
var userSelection = setOfOptions.TryGetValue(userinput3 ?? "", out var result);

var userPicked = userSelection ? result : "invalid option";


// make selection case insensitive
var userPickedLower = userinput3?.ToLower();

if (userPickedLower == "a")
{
    Console.WriteLine($"The result of adding {userInput1} and {userInput2} is: {Add(int.Parse(userInput1 ?? "0"), int.Parse(userInput2 ?? "0"))}");
    Console.WriteLine("Press any key to close");
    Console.ReadKey();
}
else if (userPickedLower == "s")
{
    Console.WriteLine($"The result of subtracting {userInput1} and {userInput2} is: {Subtract(int.Parse(userInput1 ?? "0"), int.Parse(userInput2 ?? "0"))}");
    Console.WriteLine("Press any key to close");
    Console.ReadKey();
}
else if (userPickedLower == "m")
{
    Console.WriteLine($"The result of multiplying {userInput1} and {userInput2} is: {Multiply(int.Parse(userInput1 ?? "0"), int.Parse(userInput2 ?? "0"))}");
    Console.WriteLine("Press any key to close");
    Console.ReadKey();
}
else if (userPickedLower == "d")
{
    Console.WriteLine($"The result of dividing {userInput1} and {userInput2} is: {Divide(int.Parse(userInput1 ?? "0"), int.Parse(userInput2 ?? "0"))}");
    Console.WriteLine("Press any key to close");
    Console.ReadKey();
}
else
{
    Console.WriteLine("Invalid option");
    Console.WriteLine("Press any key to close");
    Console.ReadKey();
     
}



int Add(int a, int b)
{
    return a + b;
}

int Subtract(int a, int b)
{
    return a - b;
}
 int Multiply(int a, int b)
{
    return a * b;
}

int Divide(int a, int b)
{
    return a / b;
}


