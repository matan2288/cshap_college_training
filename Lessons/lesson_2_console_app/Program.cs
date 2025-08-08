using System;

// class Calculator
// {
//     static void Main()
//     {
//         int num1, num2, sum;
//         Console.Write("Enter the first numer: "); // message to the user
//         string line = Console.ReadLine();
//         num1 = int.Parse(line); // turning "line" input from string "123" to int 123

//         Console.Write("Enter the second number: ");

//         line = Console.ReadLine();
//         num2 = int.Parse(line);
//         sum = num1 + num2;

//         Console.WriteLine("{0} + {1} = {2}", num1, num2, sum); // variable indexing 0, 1, 2
//     }
// }



// class Drill1
// {
//     static void Main()
//     {
//         Console.Write("Enter number: ");
//         int a = int.Parse(Console.ReadLine());

//         Console.Write("Enter number: ");
//         int b = int.Parse(Console.ReadLine());

//         a = a + b;
//         Console.WriteLine(a);

//         a = a - b;
//         Console.WriteLine(a);

//     }
// }


class ShekelsProgram {
    static void Main() {
        int shekel = 1;
        int shnekel = 2;
        double halfShekel = 0.5;
    
        Console.Write("Enter Shekels Amount: ");
        int shekelsAmount = int.Parse(Console.ReadLine());


        Console.Write("Enter Shnekels Amount: ");
        int ShnekelsAmount = int.Parse(Console.ReadLine());

        Console.Write("Enter Half shekels Amount: ");
        int halfShekelsAmount = int.Parse(Console.ReadLine());

        double sum = (halfShekelsAmount * halfShekel) + (shekelsAmount * shekel) + (ShnekelsAmount * shnekel);

        Console.WriteLine(sum);
    }
}


// class Calculator
// {
//     static void Main()
//     {
//         int num1, num2, sum;
//         Console.Write("Enter the first numer: "); // message to the user
//         string line = Console.ReadLine();
//         num1 = int.Parse(line); // turning "line" input from string "123" to int 123

//         Console.Write("Enter the second number: ");

//         line = Console.ReadLine();
//         num2 = int.Parse(line);
//         sum = num1 + num2;

//         Console.WriteLine("{0} + {1} = {2}", num1, num2, sum);
//     }
// }
