Console.WriteLine("Hello!");
Console.WriteLine("Input the first number:");
var firstAsText = Console.ReadLine();
var number1 = int.Parse(firstAsText);

Console.WriteLine("Input the second number:");
var secondAsText = Console.ReadLine();
var number2 = int.Parse(secondAsText);

Console.WriteLine("What do you want to do?");
Console.WriteLine("[A]dd numbers");
Console.WriteLine("[S]ubtract numbers");
Console.WriteLine("[M]ultiply numbers");
var choice = Console.ReadLine();

if (choice == "A" || choice == "a")
{
    var sum = number1 + number2;
    Console.WriteLine(
        number1 + " + " + number2 + " = " + sum);
}
else if (choice == "S" || choice == "s")
{
    var difference = number1 - number2;
    Console.WriteLine(
        number1 + " - " + number2 + " = " + difference);
}
else if (choice == "M" || choice == "m")
{
    var multiplied = number1 * number2;
    Console.WriteLine(
        number1 + " * " + number2 + " = " + multiplied);
}

else
{
    Console.WriteLine("Invalid choice");
}

Console.WriteLine("Press any key to close.");
Console.ReadKey();


//I've made a calculator. kinda copied some things but who cares. All your base are belong to us. 

//Also, I'd like to say that I made this twice now. I tried uploading this to GitHub about an hour ago

//I've never been on Github before that. Needless to say i somehow deleted the entire original project. Thanks.