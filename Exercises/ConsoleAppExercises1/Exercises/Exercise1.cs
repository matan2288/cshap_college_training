
/**
  Exercise1
  1. Get the user number input
  2. Check if the number is positive/negative/equals to zero
  3. Print an output messages accordingly
**/
#pragma warning disable CS8604
class Exercise1
{
    public static void RunExercise1()
    {
        Console.WriteLine("This is exercise 1, please type any full number of your choosing");
        int userNumber = int.Parse(Console.ReadLine());

        if (userNumber > 0)
        {
            Console.WriteLine("Your number is positive!");
        }
        else if (userNumber < 0)
        {
            Console.WriteLine("Your number is Negative!");
        }
        else if (userNumber == 0)
        {
            Console.WriteLine("Your number is Zero!");
        } else {
            Console.WriteLine("Input error");
        }
    }
}