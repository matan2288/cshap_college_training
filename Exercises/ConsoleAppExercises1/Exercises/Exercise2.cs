
using System;

/**
  Exercise2
  1. Get 2 User input numbers
  2. Check which one of them is bigger
  3. Print an output messages accordingly
**/
#pragma warning disable CS8604
class Exercise2
{
    public static void RunExercise2()
    {
        int num1 = 0, num2 = 0;

        Console.WriteLine("This is Exercise2, Please type your first number");
        num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("This is Exercise2, Please type your second number");
        num2 = int.Parse(Console.ReadLine());

        if (num1 > num2)
        {
            Console.WriteLine($"This first number {num1} is bigger then {num2}");
        }
        else if (num1 < num2)
        {
            Console.WriteLine($"This first number {num2} is bigger then {num1}");
        }
    }
}