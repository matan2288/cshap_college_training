// using System;

// class RaviaChecker
// {
//     static void Main(string[] args)
//     {
//         Console.Write("Please enter the number on your X axis: "); // Asks the user to enter the number on the X-axis.
//         int xAxis = int.Parse(Console.ReadLine() ?? "Error"); // Defining an int variable containing the number the user entered.

//         Console.Write("Please enter the number on your Y axis: ");// Asks the user to enter the number on the Y-axis.
//         int yAxis = int.Parse(Console.ReadLine() ?? "Error"); // Defining an int variable containing the number the user entered.


//         // Checks which quadrant the user is in based on the numbers they enter.
//         if (xAxis > 0 && yAxis > 0)// x - pos, y - pos.  
//         {
//             Console.WriteLine("Your numbers are in the first quadrant of the axes.");
//         }
//         else if (xAxis < 0 && yAxis > 0) // x - neg, y - pos.
//         {
//             Console.WriteLine("Your numbers are in the second quadrant of the axes.");
//         }
//         else if (xAxis < 0 && yAxis < 0) // x - neg, y - neg.
//         {
//             Console.WriteLine("Your numbers are in the third quadrant of the axes.");
//         }
//         else    // x - pos, y - neg.
//         {
//             Console.WriteLine("Your numbers are in the fourth quadrant of the axes.");
//         }


//         Console.ReadKey();
//     }
//     }