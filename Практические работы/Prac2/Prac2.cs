//Практическая работа 2. Упаковки молока

using System;
using System.Globalization;

class Prac2
{
  static void Main()
  {
    int n = Convert.ToInt32(Console.ReadLine());
    decimal minPrice = decimal.MaxValue;
    int company = 0;

    for (int i = 1; i <= n; i++)
    {
      string[] data = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
      int x1 = Convert.ToInt32(data[0]);
      int y1 = Convert.ToInt32(data[1]);
      int z1 = Convert.ToInt32(data[2]);
      int x2 = Convert.ToInt32(data[3]);
      int y2 = Convert.ToInt32(data[4]);
      int z2 = Convert.ToInt32(data[5]);
      decimal c1 = decimal.Parse(data[6], CultureInfo.InvariantCulture);
      decimal c2 = decimal.Parse(data[7], CultureInfo.InvariantCulture);

      decimal volume1 = x1 * y1 * z1 / 1000m;
      decimal volume2 = x2 * y2 * z2 / 1000m;
      int area1 = 2 * (x1 * y1 + x1 * z1 + y1 * z1);
      int area2 = 2 * (x2 * y2 + x2 * z2 + y2 * z2);

      decimal denominator = volume1 * area2 - volume2 * area1;
      decimal price = (c1 * area2 - c2 * area1) / denominator;
      if (price < minPrice)
      {
        minPrice = price;
        company = i;
      }
    }

    Console.WriteLine($"{company} {minPrice.ToString("F2", CultureInfo.InvariantCulture)}");
  }
}
