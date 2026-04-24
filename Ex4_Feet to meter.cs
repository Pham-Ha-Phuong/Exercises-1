using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter feet: ");
        double feet = double.Parse(Console.ReadLine());

        double meter = feet * 0.3048;
        Console.WriteLine("Meters = " + meter);
    }
}
