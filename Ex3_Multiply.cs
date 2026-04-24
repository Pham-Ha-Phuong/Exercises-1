using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        float a = float.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        float b = float.Parse(Console.ReadLine());

        float result = a * b;
        Console.WriteLine("Result = " + result);
    }
}
