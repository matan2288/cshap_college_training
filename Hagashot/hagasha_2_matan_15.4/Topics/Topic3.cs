
/**
  Topic 1
**/
#pragma warning disable CS8604
class IncomeTaxCalculator
{
    public static void IncomeTaxCalculatorMain()
    {
        // Define constants for role types
        int centerArea = 1;
        int northernArea = 2;
        int southernArea = 3;

        // Employee tax rates percentages
        double managerTax = 25.0;
        double employeeTax = 20.0;
        double freelancerTax = 15.0;

        // Prompt user for their role type
        Console.WriteLine("Please type here your role type(1.Manager/2.Employee/3.Freelancer)");
        int roleTypeInput = int.Parse(Console.ReadLine());

        // Prompt user for their living area
        Console.WriteLine("Please type your living area(1.Center/2.North/3.South)");
        int livingAreaInput = int.Parse(Console.ReadLine());

        // Calculate tax based on role type and living area
        switch (roleTypeInput)
        {
            // Manager tax calculation
            case 1:
                if (livingAreaInput == centerArea)
                {
                    // Manager living in the center area
                    Console.WriteLine($"Your tax is as a manager living in the center area is {managerTax}%");
                }
                else if (livingAreaInput == northernArea)
                {
                    // Manager living in the northern area with a 5% discount
                    Console.WriteLine($"Your tax is as a manager living in the northern area is {managerTax * 0.95}%");
                }
                else if (livingAreaInput == southernArea)
                {
                    // Manager living in the southern area with a 3% discount
                    Console.WriteLine($"Your tax is as a manager living in the center area is {managerTax * 0.97}%");
                }
                break;
            // Employee tax calculation
            case 2:
                if (livingAreaInput == centerArea)
                {
                    // Employee living in the center area
                    Console.WriteLine($"Your tax is as a employee living in the center area is {employeeTax}%");
                }
                else if (livingAreaInput == northernArea)
                {
                    // Employee living in the northern area with a 5% discount
                    Console.WriteLine($"Your tax is as a employee living in the northern area is {employeeTax * 0.95}%");
                }
                else if (livingAreaInput == southernArea)
                {
                    // Employee living in the southern area with a 3% discount
                    Console.WriteLine($"Your tax is as a employee living in the center area is {employeeTax * 0.97}%");
                }
                break;
            // Freelancer tax calculation
            case 3:
                if (livingAreaInput == centerArea)
                {
                    // Freelancer living in the center area
                    Console.WriteLine($"Your tax is as a freelancer living in the center area is {freelancerTax}%");
                }
                else if (livingAreaInput == northernArea)
                {
                    // Freelancer living in the northern area with a 5% discount
                    Console.WriteLine($"Your tax is as a freelancer living in the northern area is {freelancerTax * 0.95}%");
                }
                else if (livingAreaInput == southernArea)
                {
                    // Freelancer living in the southern area with a 3% discount
                    Console.WriteLine($"Your tax is as a freelancer living in the center area is {freelancerTax * 0.97}%");
                }
                break;
        }
    }
}