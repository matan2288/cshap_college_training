
using System;

/**
  Exercise5
  1. Get a number input from the user
  2. Can if it can be divided by 3 or 5
  3. Print a correct output message
**/
#pragma warning disable CS8604
class Exercise5
{
  public static void RunExercise5()
  {
    Console.WriteLine("Please type any full number to check if it can be divded by 3 or 5!");
    int userInputNumber = int.Parse(Console.ReadLine());

    if (userInputNumber % 3 == 0 || userInputNumber % 5 == 0)
    {
      Console.WriteLine("Your number can be divded by 3 or 5!");
    }
    else
    {
      Console.WriteLine("Your number CAN'T be divded by 3 or 5!");
    }
  }
}