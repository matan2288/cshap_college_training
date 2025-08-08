using System;
 
class WarmupTracker
{
  static void Main()
  {
    // Get the number of trainess for inspection
    Console.Write("Enter the number of trainess for inspection: ");
    int numOfTrainessForInspection = int.Parse(Console.ReadLine());
    string[,] trainessData = new string[numOfTrainessForInspection, 3];
 
    // Set the nested loop
    for (int i = 0; i < numOfTrainessForInspection; i++)
    {
      for (int j = 0; j < 3; j++)
      {
        switch (j)
        {
          case 0:
            Console.Write($"Enter the name of the trainee #{i + 1}:");
            break;
          case 1:
            Console.Write($"Enter the age of the trainee {trainessData[i, 0]}:");
            break;
          case 2:
            Console.Write("Did the trainee do a warmup?(Y/N):");
            break;
        }
 
        string input = Console.ReadLine();
        trainessData[i, j] = input.ToUpper();
      }
    }
 
    Console.WriteLine("Results:");
    int noWarmupCounter = 0;
    int ageSum = 0;
    // Inspect the nested loop and print the results!
    for (int i = 0; i < numOfTrainessForInspection;)
    {
      string traineeName = trainessData[i, 0];
      int traineeAge = int.Parse(trainessData[i, 1]);
      string didWarmup = trainessData[i, 2];
      if (traineeAge < 18)
      {
        Console.WriteLine($"{traineeName} is young and motivated trainee!");
      }
      if (traineeAge > 18) {
        Console.WriteLine($"Respect for {traineeName}! Doing sports at this age is motivating!");
      }
      if (didWarmup == "N") {
        noWarmupCounter += 1;
        Console.WriteLine($"Be carful {traineeName}, Warmup is important");
      }
      i++;

      Console.WriteLine($"Average trainees age is: {(double)ageSum / numOfTrainessForInspection}");
    }
    Console.WriteLine($"{noWarmupCounter} of the trainess DID NOT do any warup!");
  }
}
