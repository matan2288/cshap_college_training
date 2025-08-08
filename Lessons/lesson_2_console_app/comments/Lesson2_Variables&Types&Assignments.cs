/*
All variables in a computer are stored as binary numbers in memory. 
The ALU performs arithmetic and logical operations on these binary values, 
such as addition or subtraction. The CPU fetches the binary data, processes it in the ALU,
and stores the result back in memory or registers.
*/

//? Scoping
/* Start of the scope
    {
        / Start of the block
        int i; /local variable
        / End of the block
    }
*/

using System;
class Calculator
{
    static void Main()
    {
        int num1, num2, sum;
        Console.Write("Enter the first numer: "); // message to the user
        string line = Console.ReadLine();
        num1 = int.Parse(line); // turning "line" input from string "123" to int 123

        Console.Write("Enter the second number: ");

        line = Console.ReadLine();
        num2 = int.Parse(line);
        sum = num1 + num2;

        Console.WriteLine("{0} + {1} = {2}", num1, num2, sum);
    }
}

//? Variables & Types Examples
class VariablesProgram
{
    static void Main()
    {
        // Value types
        int age = 30;               // Integer type
        double temperature = 25.6;  // Double type
        float height = 5.9f;        // Float type (requires 'f' suffix)
        char grade = 'A';           // Character type
        bool isActive = true;       // Boolean type
        decimal salary = 5000.75m;  // Decimal type (requires 'm' suffix)

        // Reference types
        string name = "John";               // String type
        int[] numbers = { 1, 2, 3 };         // Array type (Reference type)
        Person person = new Person();      // Class type (Reference type)
        person.Name = "Alice";             // Class instance
        person.Age = 25;

        // Nullable types
        int? nullableInt = null;            // Nullable integer type
        bool? isConfirmed = null;           // Nullable boolean type

        // Implicit casting
        double heightInMeters = height;    // Implicit casting from float to double

        // Explicit casting
        double pi = 3.14159;
        int piAsInt = (int)pi;             // Explicit casting from double to int (losing precision)

        // Constant
        const double Pi = 3.14159;         // Constant value

        // Displaying values
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Temperature: " + temperature);
        Console.WriteLine("Height: " + height);
        Console.WriteLine("Grade: " + grade);
        Console.WriteLine("Is Active: " + isActive);
        Console.WriteLine("Salary: " + salary);
        Console.WriteLine("Person Name: " + person.Name);
        Console.WriteLine("Person Age: " + person.Age);
        Console.WriteLine("Nullable Integer: " + nullableInt);
        Console.WriteLine("Nullable Boolean: " + isConfirmed);
        Console.WriteLine("Height in meters: " + heightInMeters);
        Console.WriteLine("Pi as Integer: " + piAsInt);
        Console.WriteLine("Constant Pi: " + Pi);

        // Displaying array values
        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
    }

    // Example class to demonstrate reference type
    class Person
    {
        public string Name;
        public int Age;
    }
}


//? Operators


//? Integer Types
class IntegerTypes
{
    static void Main()
    {
        // Integer Types, their sizes in bits, and their ranges

        // int: 32 bits, Range: ±2,147,483,647
        int myInt = 2147483647;
        Console.WriteLine($"int (32 bits): {myInt} (Range: ±2,147,483,647)");

        // uint: 32 bits, Range: 0 to 4,294,967,295
        uint myUInt = 4294967295;
        Console.WriteLine($"uint (32 bits): {myUInt} (Range: 0 to 4,294,967,295)");

        // short: 16 bits, Range: ±32,767
        short myShort = 32767;
        Console.WriteLine($"short (16 bits): {myShort} (Range: ±32,767)");

        // ushort: 16 bits, Range: 0 to 65,535
        ushort myUShort = 65535;
        Console.WriteLine($"ushort (16 bits): {myUShort} (Range: 0 to 65,535)");

        // byte: 8 bits, Range: 0 to 255
        byte myByte = 255;
        Console.WriteLine($"byte (8 bits): {myByte} (Range: 0 to 255)");

        // sbyte: 8 bits, Range: ±127
        sbyte mySByte = 127;
        Console.WriteLine($"sbyte (8 bits): {mySByte} (Range: ±127)");

        // long: 64 bits, Range: ±9,223,372,036,854,775,807
        long myLong = 9223372036854775807L;
        Console.WriteLine($"long (64 bits): {myLong} (Range: ±9,223,372,036,854,775,807)");

        // ulong: 64 bits, Range: 0 to 18,446,744,073,709,551,615
        ulong myULong = 18446744073709551615UL;
        Console.WriteLine($"ulong (64 bits): {myULong} (Range: 0 to 18,446,744,073,709,551,615)");
    }
}


//? String Escape
class StringEscapeProgram
{
    static void Main()
    {
        // Escaping quotes within a string
        Console.WriteLine("He said \"Hello\" to me");

        // Using escape sequence for backslash in file path
        Console.WriteLine("C:\\Windows\\System");

        // Using escape sequence for newline
        Console.WriteLine("Dear Sir,\nHello!");
    }
}