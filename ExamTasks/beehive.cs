using System;

class BeehiveCheck
{
  static void Main()
  {
    // Get from the user the number of cells
    Console.WriteLine("Please insert the number of your beehive cells(more than 1)!");
    int numOfBeehiveCells = int.Parse(Console.ReadLine());

    // Check if the number inserted is correct!
    while (numOfBeehiveCells <= 0)
    {
      Console.WriteLine("Please insert the number of your beehive cells!");
      numOfBeehiveCells = int.Parse(Console.ReadLine());
    }

    // Create the array length according to it
    int[] beehive = new int[numOfBeehiveCells];

    // Get from the user each cell input and insert it to the array (can be 0 but NOT negative)
    for (int i = 0; i < beehive.Length;)
    {
      Console.WriteLine("Please insert a honey amount that is bigger or equal to 0 to your cell!");
      int userCellInput = int.Parse(Console.ReadLine());

      if (userCellInput >= 0)
      {
        beehive[i] = userCellInput;
        i++;
      }
    }
    // When all the info is inserted do: 1. Print average of whole the honey amount, 2. Print numbers of cells that includes more than 5, 3. Print the number of EMPTY (0) cells
    int sumOfHoney = 0;
    int moreThan5literCounter = 0;
    int emptyCellsCounter = 0;

    foreach (int cell in beehive)
    {
      sumOfHoney += cell;
      if (cell > 5)
      {
        moreThan5literCounter += 1;
      }
      if (cell == 0)
      {
        emptyCellsCounter += 1;
      }
    }
    Console.WriteLine($"The average of total honey is: {(double)sumOfHoney / numOfBeehiveCells}");
    Console.WriteLine($"The total cells that includes more than 5L of honey are: {moreThan5literCounter}");
    Console.WriteLine($"The total cells that are EMPTY are: {emptyCellsCounter}");
  }
}