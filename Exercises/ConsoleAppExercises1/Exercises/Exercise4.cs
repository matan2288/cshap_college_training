
using System;

/**
  Exercise4
  1. Get a number input from the user
  2. Make Sure it Zugi/Not Zugi
  3. Print an output message accordingly

**/
#pragma warning disable CS8604
class Exercise4
{
  public static void RunExercise4()
  {
    Console.WriteLine("Please type any full number to check if it is Zugi or not!");
    int userInputNumber = int.Parse(Console.ReadLine());

    if (userInputNumber % 2 == 0)
    {
      Console.WriteLine("Your number is Zugi");
    }
    else
    {
      Console.WriteLine("Your number is NOT Zugi");
    }
  }
}