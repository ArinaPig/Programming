//Практическая работа 5. Постройка дома

using System;

class Prac5
{
  static void Main()
  {
    var line = Console.ReadLine();
    if (line == null)
      return;

    string[] data = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
    int X = Convert.ToInt32(data[0]);
    int Y = Convert.ToInt32(data[1]);
    int L = Convert.ToInt32(data[2]);
    int C1 = Convert.ToInt32(data[3]);
    int C2 = Convert.ToInt32(data[4]);
    int C3 = Convert.ToInt32(data[5]);
    int C4 = Convert.ToInt32(data[6]);
    int C5 = Convert.ToInt32(data[7]);
    int C6 = Convert.ToInt32(data[8]);

    int perimeter = 2 * (X + Y);
    int minCost = L * (C2 + C6) + perimeter * (C4 + C5);

    int maxRepair = Math.Min(L, Math.Max(X, Y));
    for (int repaired = 0; repaired <= maxRepair; repaired++)
    {
      int demolished = L - repaired;
      int toBuild = perimeter - repaired;

      int maxReuse = Math.Min(demolished, toBuild);
      for (int reused = 0; reused <= maxReuse; reused++)
      {
        int newWall = toBuild - reused;
        int waste = demolished - reused;
        int cost = repaired * C1 + demolished * C2 + reused * C3
          + newWall * (C4 + C5) + waste * C6;

        if (cost < minCost)
        {
          minCost = cost;
        }
      }
    }

    Console.WriteLine(minCost);
  }
}
