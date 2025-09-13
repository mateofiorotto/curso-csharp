int op = 1;
int num1 = 4;
int num2 = 2;
int result = 1;

Console.WriteLine("Select 0 or 1 for sum, 2 for subtract, 3 for multiply, 4 for divide");

switch (op)
{
    case < 0:
    case > 100:
        Console.WriteLine("Out of bounds");
        break;
    case 0:
    case 1:
        Console.WriteLine("Option 0/1 Selected");
        result = num1 + num2;
        break;
    case 2:
        Console.WriteLine("Option 2 Selected");
        result = num1 - num2;
        break;
    case 3:
        Console.WriteLine("Option 3 Selected");
        result = num1 * num2;
        break;
    case 4:
        Console.WriteLine("Option 4 Selected");
        result = num1 / num2;
        break;
    case > 5 and < 10: // tambien se usa el or
        Console.WriteLine("Option within 6 and 9");
        break;
    default:
        Console.WriteLine("Invalid Option");
        break;
}

Console.WriteLine("Result: " + result);