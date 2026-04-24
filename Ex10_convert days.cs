using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of days: ");
        int days = int.Parse(Console.ReadLine());

        int years = days / 365;
        int weeks = (days % 365) / 7;
        int remainingDays = (days % 365) % 7;

        Console.WriteLine("Years: " + years);
        Console.WriteLine("Weeks: " + weeks);
        Console.WriteLine("Days: " + remainingDays);
    }
}
