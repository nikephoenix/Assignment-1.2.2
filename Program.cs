// See https://aka.ms/new-console-template for more information

// Write a C# Sharp program to find the sum of first 10 natural numbers.
using System;
class Program
{
    static void Main()
    {
        int sum = 0;
        for (int i = 1; i <= 10; i++)
        {
            sum += i;
        }
        Console.WriteLine("The first 10 natural numbers are :\r\n1 2 3 4 5 6 7 8 9 10");
        Console.WriteLine($"The Sum is: {sum}");
    }
}
