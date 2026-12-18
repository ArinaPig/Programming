using System;

class Lab7
{
  static void Main()
  {
    Console.WriteLine("Задание массива a");
    Console.Write("Введите n (количество строк массива): ");
    int n = Convert.ToInt32(Console.ReadLine());
    int[][] a = new int[n][];
    for (int i = 0; i < n; i++)
    {
      Console.Write($"Введите длину {i + 1} строки: ");
      int length = Convert.ToInt32(Console.ReadLine());
      a[i] = new int[length];
      for (int j = 0; j < length; j++)
      {
        Console.Write($"a[{i}][{j}] = ");
        a[i][j] = Convert.ToInt32(Console.ReadLine());
      }
    }

    foreach (int[] row in a)
    {
      foreach (int elem in row)
      {
        Console.Write($" {elem}");
      }
      Console.WriteLine();
    }


    Console.WriteLine("\n\nЗадание 1");
    for (int i = 0; i < n; i++)
    {
      long sum = 0;
      foreach (int elem in a[i])
      {
        sum += elem;
      }
      Console.WriteLine($"Сумма элементов строки {i + 1}: {sum}");
    }


    Console.WriteLine("\n\nЗадание 2");
    int longest = -1;
    for (int i = 0; i < n; i++)
    {
      foreach (int elem in a[i])
      {
        if (elem > 0)
        {
          if (longest == -1 || a[i].Length > a[longest].Length)
          {
            longest = i;
          }
          break;
        }
      }
    }
    if (longest == -1)
    {
      Console.WriteLine("Нет положительных элементов.");
    }
    else
    {
      Console.WriteLine($"Номер самой длинной строки с положительным элементом: {longest + 1}");
    }


    Console.WriteLine("\n\nЗадание 3");
    for (int i = 0; i < n; i++)
    {
      Console.Write($"Строка {i + 1}: ");
      if (a[i].Length == 0)
      {
        Console.WriteLine("EMPTY");
      }
      else
      {
        int max = a[i][0];
        foreach (int elem in a[i])
        {
          if (elem > max)
          {
            max = elem;
          }
        }
        Console.WriteLine(max);
      }
    }


    Console.WriteLine("\n\nЗадание 4");
    int[][] reversed_a = new int[n][];
    for (int i = 0; i < n; i++)
    {
      int length = a[i].Length;
      reversed_a[i] = new int[length];
      for (int j = 0; j < length; j++)
      {
        reversed_a[i][j] = a[i][length - 1 - j];
        Console.Write($"{reversed_a[i][j]} ");
      }
      Console.WriteLine();
    }


    Console.WriteLine("\n\nЗадание 5");
    int[][] a5 = new int[n][];
    for (int i = 0; i < n; i++)
    {
      a5[i] = new int[i + 1];
      for (int j = 0; j < a5[i].Length; j++)
      {
        a5[i][j] = i + j;
        Console.Write($"{a5[i][j]} ");
      }
      Console.WriteLine();
    }


    Console.WriteLine("\n\nЗадание 6");
    Console.Write("Введите индекс k: ");
    int k = Convert.ToInt32(Console.ReadLine());
    bool found = false;
    for (int i = 0; i < n; i++)
    {
      if (k >= 0 && k < a[i].Length)
      {
        Console.WriteLine($"a[{i}][{k}] = {a[i][k]}");
        found = true;
      }
    }
    if (!found)
    {
      Console.WriteLine("Элементов с таким индексом нет.");
    }


    Console.WriteLine("\n\nЗадание 7");
    int maxRow = -1;
    decimal maxAverage = 0;
    for (int i = 0; i < n; i++)
    {
      if (a[i].Length > 0)
      {
        decimal sum = 0;
        foreach (int elem in a[i])
        {
          sum += elem;
        }
        decimal average = sum / a[i].Length;
        if (maxRow == -1 || average > maxAverage)
        {
          maxRow = i;
          maxAverage = average;
        }
      }
    }
    Console.WriteLine($"Индекс строки с наибольшим средним: {maxRow}");


    Console.WriteLine("\n\nЗадание 8");
    int lastRow = -1;
    int maxCount = 0;
    for (int i = 0; i < n; i++)
    {
      int rowMax = 0;
      foreach (int elem in a[i])
      {
        int count = 0;
        foreach (int other in a[i])
        {
          if (other == elem)
          {
            count++;
          }
        }
        if (count > rowMax)
        {
          rowMax = count;
        }
      }
      if (rowMax >= 2 && rowMax >= maxCount)
      {
        maxCount = rowMax;
        lastRow = i;
      }
    }
    if (lastRow == -1)
    {
      Console.WriteLine("В массиве нет строк с одинаковыми элементами.");
    }
    else
    {
      Console.WriteLine($"Номер последней строки с максимальным количеством одинаковых элементов: {lastRow + 1}");
    }


    Console.WriteLine("\n\nЗадание 9");
    Console.Write("Введите количество строк массива b: ");
    int m = Convert.ToInt32(Console.ReadLine());
    int[][] b = new int[m][];
    for (int i = 0; i < m; i++)
    {
      Console.Write($"Введите длину строки {i + 1}: ");
      int length = Convert.ToInt32(Console.ReadLine());
      b[i] = new int[length];
      for (int j = 0; j < length; j++)
      {
        Console.Write($"b[{i}][{j}] = ");
        b[i][j] = Convert.ToInt32(Console.ReadLine());
      }
    }

    int rows;
    if (2 * n - 1 > 2 * m)
    {
      rows = 2 * n - 1;
    }
    else
    {
      rows = 2 * m;
    }

    int[][] ab = new int[rows][];
    for (int i = 0; i < rows; i++)
    {
      if (i % 2 == 0 && i / 2 < n)
      {
        ab[i] = a[i / 2];
      }
      else if (i % 2 == 1 && i / 2 < m)
      {
        ab[i] = b[i / 2];
      }
      else
      {
        ab[i] = new int[0];
      }

      foreach (int elem in ab[i])
      {
        Console.Write($"{elem} ");
      }
      Console.WriteLine();
    }
  }
}
