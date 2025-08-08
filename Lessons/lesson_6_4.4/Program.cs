using System;

class Lesson6Loops
{
    static void Main()
    {
        // int i = 0;
        // while (i < 5)
        // {
        //     Console.WriteLine(i);
        //     i++;
        // }
        // Console.WriteLine("End of while loop");

        // for (int j = 0; j < 5; j++)
        // {
        //     Console.WriteLine(j);
        // }
        // Console.WriteLine("End of for loop");


        // int total = 0;
        // Console.WriteLine("Please type a number, the program will stop when you will click enter on an empty input");
        // string line = Console.ReadLine();

        // while (line != "")
        // {
        //     int number = int.Parse(line);
        //     total = total + number;
        //     line = Console.ReadLine();
        // }
        // Console.WriteLine("The total is {0}", total);


        // int number = int.Parse(Console.ReadLine());
        // int timesSomething = 1;

        // while (timesSomething <= 10) {
        //     Console.WriteLine($"user input {number} * {timesSomething}");
        //     timesSomething ++;
        // }


        Console.WriteLine("type your password");
        string password = Console.ReadLine();

        string savedPassword = "1234";
        int attempts = 0;


        while (attempts <= 3)
        {

            if (password != savedPassword)
            {
                Console.WriteLine("Wrong! Please type your password again");
                attempts++;
                password = Console.ReadLine();
            }
            else
            {
                Console.WriteLine($"Correct password! you did it in {attempts} tries");
                break;
            }

        }

        Console.WriteLine();
        int userNumberInput = int.Parse(Console.ReadLine());

    }

}