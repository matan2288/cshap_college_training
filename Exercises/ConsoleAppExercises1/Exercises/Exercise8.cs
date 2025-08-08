
/**
  Exercise8
  1. Get the user input
  2. Check if is uppercase char, lowercase char or a number
  3. Print an output messages accordingly
**/

using System.Linq;
#pragma warning disable CS8604
class Exercise8
{
    public static void RunExercise8()
    {
        Console.WriteLine("Type whatever you want");
        string userInput = Console.ReadLine();

        if (userInput.All(char.IsDigit))
        {
            Console.WriteLine("The input contains only numbers.");
        }
        else if (userInput.All(char.IsUpper))
        {
            Console.WriteLine("The input contains only uppercase letters.");
        }
        else if (userInput.All(char.IsLower))
        {
            Console.WriteLine("The input contains only lowercase letters.");
        }
        else
        {
            Console.WriteLine("The input contains a mix of characters.");
        }
    }
}