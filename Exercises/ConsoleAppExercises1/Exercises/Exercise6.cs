
using System;

/**
  Exercise6
  1. Get a an age input from the user
  2. Categorize it by your preferences
  3. Decide if the user is young, adult or old
  4. Print the right output message accordingly
**/
#pragma warning disable CS8604
class Exercise6
{
  public static void RunExercise6()
  {
    bool isYoungCategory, isAdultCategory, isOldCategory;
    int userInputNumber = 1;

    Console.WriteLine("Please type your age between 1-120!");
    userInputNumber = int.Parse(Console.ReadLine());

    isYoungCategory = userInputNumber > 0 && userInputNumber <= 18;
    isAdultCategory = userInputNumber > 18 && userInputNumber <= 65;
    isOldCategory = userInputNumber > 65 && userInputNumber <= 120;

    if (isYoungCategory)
    {
      Console.WriteLine("Your are young!");
    }
    else if (isAdultCategory)
    {
      Console.WriteLine("You're an adult!");
    }
    else if (isOldCategory)
    {
      Console.WriteLine("You're old!");
    }
    else
    {
      Console.WriteLine("Invalid age!");
    }
  }
}