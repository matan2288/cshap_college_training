
using System;
#pragma warning disable CS8604
class ConsoleExercises
{
    public static void Main()
    {

        Console.WriteLine("This is the upper level file, Please type a number only between 1-20");
        int selectedExercise = int.Parse(Console.ReadLine());

        switch (selectedExercise)
        {
            case 1:
                Exercise1.RunExercise1();
                break;
            case 2:
                Exercise2.RunExercise2();
                break;
            case 3:
                Exercise3.RunExercise3();
                break;
            case 4:
                Exercise4.RunExercise4();
                break;
            case 5:
                Exercise5.RunExercise5();
                break;
            case 6:
                Exercise6.RunExercise6();
                break;
            case 7:
                Exercise7.RunExercise7();
                break;
            case 8:
                Exercise8.RunExercise8();
                break;
            case 9:
                Exercise9.RunExercise9();
                break;
            default:
                Console.WriteLine("Input error, Please type a number only between 1-20");
                break;
        }
    }
}