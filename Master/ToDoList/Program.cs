using System;
using System.Collections.Generic;



Console.WriteLine("Hello!");
Console.WriteLine("What do you want to do");

var setOfOptions= new Dictionary<string, string>
{
    {"S", "[S]ee all TODOS"},
    {"A", "[A]dd a TODO"},
    {"R", "[R]emove a TODO"},
    {"E", "[E]xit"}
};

foreach (var option in setOfOptions)
{
    Console.WriteLine(option.Value);

}
string? userInput = Console.ReadLine();

Console.WriteLine($"You entered {userInput}");

var userPicked = setOfOptions.TryGetValue(userInput ?? "", out var result) ? result: "Invalid option";

Console.WriteLine(userPicked);
int _number = 4;

