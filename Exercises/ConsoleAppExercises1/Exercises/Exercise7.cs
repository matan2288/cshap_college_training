
/**
  Exercise7
  1. Get the user password input
  2. Check if the password matches the defined password
  3. Print an output messages accordingly
**/
#pragma warning disable CS8604
class Exercise7
{
    public static void RunExercise7()
    {
        string existingSavedPassword = "12345";

        Console.WriteLine("Please type a Username");
        string usernameInput = Console.ReadLine();

        Console.WriteLine("Please type a password");
        string userPasswordInput = Console.ReadLine();

        if (userPasswordInput == existingSavedPassword && !string.IsNullOrWhiteSpace(usernameInput))
        {
            Console.WriteLine("Login Successful!");
        }
        else
        {
            Console.WriteLine("Wrong password!");
        }
    }
}