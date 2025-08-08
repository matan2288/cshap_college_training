/**
    Topic 2
**/
#pragma warning disable CS8604
class CalculateElectricityBill
{
    public static void CalculateElectricityBillMain()
    {
        // Define tariffs for different days in shekels sheqels per hour
        int mondayToFridayTariff = 5;
        int saturdayTariff = 2;
        int sundayTariff = 3;

        // Prompt user for the day of the week
        Console.WriteLine("Please type your day of the week (1.Monday/2.Thuesday/3.Wednesday/4.Thursday/5.Friday/6.Saturday/7.Sunday) to calculate your hourly tariff");
        int userInputDayOfTheWeek = int.Parse(Console.ReadLine());

        // Prompt user for the hour of the day
        Console.WriteLine("Please type your hour of the day(numbers between 0-23)");
        int userInputHourOfTheDay = int.Parse(Console.ReadLine());

        // Determine the tariff based on the day of the week and hour of the day
        switch (userInputDayOfTheWeek)
        {
            // Monday to Friday tariff calculation
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
                if (userInputHourOfTheDay <= 21 && userInputHourOfTheDay >= 17) // Rush hours
                {
                    // Calculate and display tariff for Monday to Friday rush hours
                    Console.WriteLine($"Your Tariff in Monday to Friday Rush Hours is {mondayToFridayTariff * 1.5} sheqels per hour.");
                }
                else if (userInputHourOfTheDay >= 0 && userInputHourOfTheDay <= 6 && userInputHourOfTheDay == 0) // Night hours
                {
                    // Calculate and display tariff for Monday to Friday night hours
                    Console.WriteLine($"Your Tariff in Monday to Friday Night Hours is {mondayToFridayTariff * 0.7} sheqels per hour.");
                }
                else // Normal hours
                {
                    // Calculate and display tariff for Monday to Friday normal hours
                    Console.WriteLine($"Your Tariff in Monday to Friday Normal Hours is {mondayToFridayTariff} sheqels per hour.");
                }
                break;

            // Saturday tariff calculation
            case 6:
                if (userInputHourOfTheDay <= 21 && userInputHourOfTheDay >= 17) // Rush hours
                {
                    // Calculate and display tariff for Saturday rush hours
                    Console.WriteLine($"Your Tariff in Saturday Rush Hours is {saturdayTariff * 1.5} sheqels per hour.");
                }
                else if (userInputHourOfTheDay >= 0 && userInputHourOfTheDay <= 6 && userInputHourOfTheDay == 0) // Night hours
                {
                    // Calculate and display tariff for Saturday night hours
                    Console.WriteLine($"Your Tariff in Saturday Night Hours is {saturdayTariff * 0.7} sheqels per hour.");
                }
                else // Normal hours
                {
                    // Calculate and display tariff for Saturday normal hours
                    Console.WriteLine($"Your Tariff in Saturday Normal Hours is {saturdayTariff} sheqels per hour.");
                }
                break;

            // Sunday tariff calculation
            case 7:
                if (userInputHourOfTheDay <= 21 && userInputHourOfTheDay >= 17) // Rush hours
                {
                    // Calculate and display tariff for Sunday rush hours
                    Console.WriteLine($"Your Tariff in Sunday Rush Hours is {sundayTariff * 1.5} sheqels per hour.");
                }
                else if (userInputHourOfTheDay >= 0 && userInputHourOfTheDay <= 6 && userInputHourOfTheDay == 0) // Night hours
                {
                    // Calculate and display tariff for Sunday night hours
                    Console.WriteLine($"Your Tariff in Sunday Night Hours is {sundayTariff * 0.7} sheqels per hour.");
                }
                else // Normal hours
                {
                    // Calculate and display tariff for Sunday normal hours
                    Console.WriteLine($"Your Tariff in Sunday Normal Hours is {sundayTariff} sheqels per hour.");
                }
                break;
        }
    }
}