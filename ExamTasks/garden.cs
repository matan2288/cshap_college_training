using System;

class DaliaFlowers
{
  static void Main()
  {
    //Ask the user to insert the number of flowers (full num)
    Console.WriteLine("Please insert the number of flowers in the HAMAMA(note: more than 0!)");
    int numOfFlowers = int.Parse(Console.ReadLine());

    // Check if the number inserted is correct!
    while (numOfFlowers <= 0)
    {
      Console.WriteLine("Please insert the correct number of flowers!");
      numOfFlowers = int.Parse(Console.ReadLine());
    }

    string[] garden = new string[numOfFlowers];
    string rose, tulip, sunflower, lilach, other;

    for (int i = 0; i < numOfFlowers;)
    {
      Console.WriteLine("Please insert the currect chars only R/T/S/L/O)");
      string flowerChar = Console.ReadLine();
      if (flowerChar == "R" || flowerChar == "T" || flowerChar == "S" || flowerChar == "L" || flowerChar == "O")
      {
        switch (flowerChar)
        {
          case "R":
            rose = "Rose's";
            Console.WriteLine("'R' Stands for 'Rose', a pink flower!'");
            break;
          case "T":
            tulip = "Tulips's"
            Console.WriteLine("'T' Stands for 'Tulip', a red flower!");
            break;
          case "S":
            sunflower = "Sunflower's"
            Console.WriteLine("'S' Stands for 'Sunflower', a yellow flower!");
            break;
          case "L":
            lilach = "Lilach's"
            Console.WriteLine("'L' Stands for 'Lilach, a purple flower!'!");
            break;
          case "O":
            other = "Other Flowers"
            Console.WriteLine("'O' Stands for 'Other'!");
            break;
        }
        garden[i] = flowerChar;
        i++;
      }
      else
      {
        Console.WriteLine("Please type a valid char!");
      }

    }
    // Count and print all flower types
    roseCounter = 0, int tulipCounter = 0, sunflowerCounter = 0, lilachCounter = 0, otherCounter = 0;
    foreach (string flower in garden) {
      switch (flower)
      {
        case "R":
          roseCounter++;
          break;
        case "T":
          tulipCounter++;
          break;
        case "S":
          sunflowerCounter++;
          break;
        case "L":
          lilachCounter++;
          break;
        case "O":
          otherCounter++;
          break;
      }
    }
    Console.WriteLine($"Number of {rose}: {roseCounter}, Number of {tulip}: {tulipCounter}, Number of {sunflower}: {sunflowerCounter}, {lilach}: {lilachCounter}, Number of {other}: {otherCounter}");

  }

   if(lilachCounter >= 1) {
    Console.WriteLine("Lilach brings nice smell!");
   }

     if(roseCounter == 0) {
        Console.WriteLine("Dalia is worried! There is no roses at the garden!");
   }
}