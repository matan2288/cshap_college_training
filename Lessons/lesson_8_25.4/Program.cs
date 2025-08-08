using System;

class Lesson8Arrays
{
    static void Main()
    {
        // Creating arrays

        // string[] cars = { "BMW", "VOLVO", "AUDI", "FORD" };

        // // Check length
        // Console.WriteLine(cars.Length);

        // for (int i = 0; i < cars.Length; i++)
        // {
        //     Console.WriteLine($"Brand: {cars[i]}");
        // }

        // Matrix array type is [,]
        // int[,] matrix = {{1 ,2 , 3}, {4, 5, 6}};

        // for(int i = 0; i < matrix.GetLength(0); i++) {
        //     for(int j = 0; j < matrix.GetLength(1); j++) {
        //         Console.WriteLine($"{matrix[i,j]} ");
        //     }
        //         Console.WriteLine();
        //     }
        // }

        //step description  input ouput/condition 

        int[] grades = new int[5];
        int sum = 0;

        for (int i = 0; i < grades.Length; i++) {
          Console.WriteLine("Please type a number between 0-100");
          grades[i] = int.Parse(Console.ReadLine());
          sum += grades[i];
        }

        Console.WriteLine($"Your average is {sum / grades.Length}");

    }
}