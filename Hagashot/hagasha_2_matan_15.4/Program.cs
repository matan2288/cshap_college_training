
using System;
#pragma warning disable CS8604
class ConsoleExercises
{
    public static void Main()
    {

        Console.WriteLine("This is the upper level file, Please type a number only between 1-3");
        int selectedTopic = int.Parse(Console.ReadLine());

        switch (selectedTopic)
        {
            case 1:
                AccessManagementHandler.AccessManagementHandlerMain();
                break;
            case 2:
                CalculateElectricityBill.CalculateElectricityBillMain();
                break;
            case 3:
                IncomeTaxCalculator.IncomeTaxCalculatorMain();
                break;
            default:
                Console.WriteLine("Input error, Please type a number only between 1-20");
                break;
        }
    }
}