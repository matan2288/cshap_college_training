
/**
  Exercise9
  1. Get the Year number input
  2. Check if the inserted year is a leap year
  3. Print an output messages accordingly
**/
#pragma warning disable CS8604
class Exercise9
{
     public static void RunExercise9()
     {
          Console.WriteLine("Please type an year between 0-2025");
          int userYearInput = int.Parse(Console.ReadLine());
          bool isLeapYearCheck1RemainderLess = (userYearInput % 4) = 0;
          bool isLeapYearCheck21RemainderLess = (userYearInput % 100) = 0;
          bool isLeapYearCheck31RemainderLess = (userYearInput % 400) = 0;

          if (userYearInput < 0 && userYearInput > 2025)
          {
               Console.WriteLine("Please type a valid year!");
          }

          if (isLeapYearCheck1RemainderLess && isLeapYearCheck2RemainderLess && isLeapYearCheck3RemainderLess)
          {
               Console.WriteLine("The Year is a Leap Year!!");
          }
          else if (isLeapYearCheck1RemainderLess && !isLeapYearCheck21RemainderLess)
          {
               Console.WriteLine("The Year is a Leap Year!!");
          }
          else if (isLeapYearCheck1RemainderLess)
          {
               Console.WriteLine("The Year is a Leap Year!!");
          }
          else
          {
               Console.WriteLine("The Year is a Leap Year!!");
          }

     }
}