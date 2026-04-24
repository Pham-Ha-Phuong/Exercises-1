using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Celsius: ");
        double c = double.Parse(Console.ReadLine());

        double f = (c * 9 / 5) + 32;
        Console.WriteLine("Fahrenheit = " + f);

        Console.Write("Enter Fahrenheit: ");
        double f2 = double.Parse(Console.ReadLine());

        double c2 = (f2 - 32) * 5 / 9;
        Console.WriteLine("Celsius = " + c2);
    }
}
