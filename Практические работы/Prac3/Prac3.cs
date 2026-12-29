//Практическая работа 3. Отбор в разведку

using System;

class Prac3
{
  static void Main()
  {
    int n = Convert.ToInt32(Console.ReadLine());

    int rows = 1;
    while (n / rows > 3)
    {
      rows *= 2;
    }

    int size = n / rows;
    int largerRows = n % rows;
    int count = 0;

    if (size == 3)
      count = rows - largerRows;
    else if (size == 2)
      count = largerRows;

    Console.WriteLine(count);
  }
}
