using System;

class PregnancyTracker
{
    static void Main()
    {
        // Get the number of women for inspection
        Console.Write("Enter the number of women for inspection: ");
        int numOfWomenForInspection = int.Parse(Console.ReadLine());
        string[,] womenData = new string[numOfWomenForInspection, 3];
        // Set the nested loop
        for (int i = 0; i < numOfWomenForInspection; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                switch (j)
                {
                    case 0:
                        Console.Write($"Enter the name of woman #{i + 1}: ");
                        break;
                    case 1:
                        Console.Write($"Enter pregnancy week for {womenData[i, 0] ?? "this woman"}: ");
                        break;
                    case 2:
                        Console.Write("Does she feel sick? (Y/N): ");
                        break;
                }

                string input = Console.ReadLine();
                womenData[i, j] = input.ToUpper();
            }
        }

        Console.WriteLine("Results:");
        int totalWeeks = 0;
        int countWithSickness = 0;

        // Inspect the nested loop and print the results!
        for (int i = 0; i < numOfWomenForInspection; i++)
        {
            string name = womenData[i, 0];
            int week = int.Parse(womenData[i, 1]);
            string sickness = womenData[i, 2];
           // Sum the weeks!
            totalWeeks += week;

            if (sickness == "Y")
                countWithSickness++;
            if (week >= 28)
                Console.WriteLine($"Last thired for {name}, almost done with it!");
            else if (week < 12 && sickness == "Y")
                Console.WriteLine($"{name}: started the preganancy with sickness, classic!");
        }

        double averageWeeks = (double)totalWeeks / numOfWomenForInspection;
        Console.WriteLine($"Total women with sickness: {countWithSickness}");
        Console.WriteLine($"Average pregnancy week: {averageWeeks}");
    }
}
