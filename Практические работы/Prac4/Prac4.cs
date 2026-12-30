//Практическая работа 4. Крестьянин и черт

using System;

class Prac4
{
  static void Main()
  {
    long maxN = Convert.ToInt64(Console.ReadLine());
    long count = 0;

    for (long step = 1; step <= maxN; step = 2 * step + 1)
    {
      count += maxN / step;
    }

    Console.WriteLine(count);
  }
}
