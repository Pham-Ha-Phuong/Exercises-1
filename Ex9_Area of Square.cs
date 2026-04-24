using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter side: ");
        double a = double.Parse(Console.ReadLine());

        double area = a * a;
        Console.WriteLine("Area = " + area);
    }
}
