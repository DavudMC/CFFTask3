// See https://aka.ms/new-console-template for more information
using ConsoleAppEnum;

Console.WriteLine("Enter color code (1-4)");
string num = Convert.ToString(Console.ReadLine());
if(int.TryParse(num,out int colorCode))
{
    
    if (Enum.IsDefined(typeof(ColorType),colorCode))
    {
        ColorType colorType = (ColorType)colorCode;
        Console.WriteLine($"Selected color: {colorType}");
    }
    else
    {
        Console.WriteLine("Invalid color code");
    }
    
}
else
{
    Console.WriteLine("Invalid input. Please enter valid number.");
}
