
using System;

/**
  Exercise3
  1. Get a grade number input from the user
  2. Make Sure it is between 0-100
  3. Check invalid values
  4. Print a positive/negative output accordingly: Excellent/Good/Bad
**/
#pragma warning disable CS8604
class Exercise3
{
    public static void RunExercise3()
    {
      Console.WriteLine("Please type your grade between 0-100 only");

      int userGradeInput = int.Parse(Console.ReadLine());

      if(userGradeInput > 0 && userGradeInput <= 100) {
        if (userGradeInput >= 85) {
            Console.WriteLine("Excellent!");
        } 
        else if (userGradeInput >= 65) {
            Console.WriteLine("Good");
        } 
        else if (userGradeInput < 65) {
            Console.WriteLine("Bad");           
        } 
      }
    }
}