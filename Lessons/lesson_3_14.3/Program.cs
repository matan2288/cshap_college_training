using System;

//** If statements / Switch Cases **/ 


// //? 1. First Example
// class Even
// {
//     static void Main()
//     {
//         int num;
//         Console.Write("Enter a number: ");
//         num = int.Parse(Console.ReadLine());

//         if (num % 2 == 0) {
//             Console.WriteLine("The number {0} is even", num);
//         }
//         else {
//             Console.WriteLine("The number {0} is odd", num);
//         }
//     }
// }

//? 2. Second Example

// class Greetings
// {
//     static void Main()
//     {
//         Console.Write("Is it morning (m) or afternoon (a)? ");
//         string replay = Console.ReadLine();

//         if (replay == "m" || replay == "M") {
//             Console.WriteLine("Good Morning!");
//         } else if (replay == "a" || replay == "A") {
//             Console.WriteLine("Good Afternoon!");
//         }
//         else {
//             Console.WriteLine("Please type 'm' or 'a'!");
//         }

//     }
// }


//? 3. Third Example
// class NumbersCheck
// {
//     static void Main()
//     {
//         Console.WriteLine("Enter first number:");
//         int firstNumber = int.Parse(Console.ReadLine());

//         Console.WriteLine("Enter second number:");
//         int secondNumber = int.Parse(Console.ReadLine());

//         int differentIsSum = firstNumber + secondNumber;
//         int equalIsSumTimesThree = (firstNumber + secondNumber) * 3;

//         if (firstNumber != secondNumber) {
//             Console.WriteLine("The numbers are different and their sum * 3 is: {0}", differentIsSum);
//         }
//         else if (firstNumber == secondNumber) {
//             Console.WriteLine("The numbers are equal and their sum * 3 is: {0}", equalIsSumTimesThree);
//         }

//     }
// }


//? 4. Fourth Example
class NumbersCheck2
{
    static void Main()
    {
        Console.WriteLine("Enter first number:");
        int firstNumber = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter second number:");
        int secondNumber = int.Parse(Console.ReadLine());

        int differentIsSum = firstNumber + secondNumber;
        int equalIsSumTimesThree = (firstNumber + secondNumber) * 3;

        if (firstNumber != secondNumber) {
            Console.WriteLine("The numbers are different and their sum is: {0}", differentIsSum);
        }
        else if (firstNumber == secondNumber) {
            Console.WriteLine("The numbers are equal and their sum * 3 is: {0}", equalIsSumTimesThree);
        }

    }
}