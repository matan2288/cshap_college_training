/**
    Topic 1
**/
#pragma warning disable CS8604
class AccessManagementHandler
{
    // Entry point for the Access Management Handler
    public static void AccessManagementHandlerMain()
    {
        // Define user status constants
        int userIsActive = 1;
        int userIsInactive = 2;
        int userIsBanned = 3;

        // Prompt user for their authorization type
        Console.WriteLine("Please type a number according to your user name authorization rule(1.Admin/2.User/3.Guest)");
        int userAuthTypeInput = int.Parse(Console.ReadLine());

        // Prompt user for their account status
        Console.WriteLine("Please type a number according to your user name status(1.Active/2.Inactive/3.Banned)");

        // Handle different user authorization types
        switch (userAuthTypeInput)
        {
            case 1: // Admin user
                int adminUserInputStatus = int.Parse(Console.ReadLine());
                if (adminUserInputStatus == userIsActive)
                {
                    // Admin user with active status
                    Console.WriteLine("Full Access For Admin User!");
                }
                else if (adminUserInputStatus == userIsInactive)
                {
                    // Admin user with inactive status
                    Console.WriteLine("Please restart your account");
                }
                else if (adminUserInputStatus == userIsBanned)
                {
                    // Admin user with banned status
                    Console.WriteLine("Access blocked!");
                }
                break;

            case 2: // Normal user
                int normalUserStatusInput = int.Parse(Console.ReadLine());
                if (normalUserStatusInput == userIsActive)
                {
                    // Normal user with active status
                    Console.WriteLine("Normal access for a normal User!");
                }
                else if (normalUserStatusInput == userIsInactive)
                {
                    // Normal user with inactive status
                    Console.WriteLine("Please contact support!");
                }
                else if (normalUserStatusInput == userIsBanned)
                {
                    // Normal user with banned status
                    Console.WriteLine("Access blocked!");
                }
                break;

            case 3: // Guest user
                // Guest user has limited access
                Console.WriteLine("Limited Access For Guests");
                break;
        }
    }
}