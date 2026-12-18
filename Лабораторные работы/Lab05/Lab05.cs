using System;

class Lab5
{
  static void Main()
  {
    Console.WriteLine("Задание 1");
    Console.Write("Введите число M: ");
    int M = Convert.ToInt32(Console.ReadLine());

    Console.Write("Введите длину массива n: ");
    int n = Convert.ToInt32(Console.ReadLine());
    int[] X = new int[n];
    Console.WriteLine($"Введите {n} целых чисел. В списке должны быть положительные, отрицательные числа и равные нулю.");
    for (int i = 0; i < n; i++)
    {
      X[i] = Convert.ToInt32(Console.ReadLine());
    }

    long limit = Math.Abs((long)M);
    int count1 = 0;
    foreach (int elem in X)
    {
      if (Math.Abs((long)elem) > limit)
      {
        count1++;
      }
    }

    int[] Y = new int[count1];
    int index = 0;
    foreach (int elem in X)
    {
      if (Math.Abs((long)elem) > limit)
      {
        Y[index] = elem;
        index++;
      }
    }

    Console.WriteLine($"M = {M}");
    Console.Write("X = ");
    foreach (int elem in X)
    {
      Console.Write($"{elem} ");
    }

    Console.WriteLine();
    Console.Write("Y = ");
    foreach (int elem in Y)
    {
      Console.Write($"{elem} ");
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 2");
    int[] numbers2 = { -1, -2, 0, -3, -4, -5, 1, 2, 0, 4, -6, -7, 8, 9, 10 };

    int negativeCount = 0;
    int currentLength = 0;
    int longestLength = 0;
    foreach (int elem in numbers2)
    {
      if (elem < 0)
      {
        negativeCount++;
        currentLength++;
        if (currentLength > longestLength)
        {
          longestLength = currentLength;
        }
      }
      else
      {
        currentLength = 0;
      }
    }

    Console.WriteLine($"Количество отрицательных чисел: {negativeCount}");
    Console.WriteLine($"Максимальное количество отрицательных чисел подряд: {longestLength}");


    Console.WriteLine("\n\nЗадание 3");
    int[] numbers3 = { 4, 7, 2, 7, 0, -1, 3, 5, 7, -4, 1, 2, 6, 4, 0 };

    int max3 = numbers3[0];
    int count3 = 0;
    foreach (int elem in numbers3)
    {
      if (elem > max3)
      {
        max3 = elem;
        count3 = 1;
      }
      else if (elem == max3)
      {
        count3++;
      }
    }

    Console.WriteLine($"Максимум: {max3}");
    Console.WriteLine($"Количество вхождений: {count3}");


    Console.WriteLine("\n\nЗадание 4");
    decimal[] prices = { 80m, 100m, 120m, 45m, 65m, 150m, 200m, 95m, 180m, 250m };
    Console.Write("Введите x: ");
    decimal x = Convert.ToDecimal(Console.ReadLine());

    for (int i = 0; i < prices.Length; i++)
    {
      if (prices[i] < x)
      {
        prices[i] *= 0.97m;
      }
      else
      {
        prices[i] *= 0.95m;
      }
    }

    decimal min4 = prices[0];
    decimal max4 = prices[0];
    foreach (decimal price in prices)
    {
      if (price < min4)
      {
        min4 = price;
      }
      if (price > max4)
      {
        max4 = price;
      }
    }

    Console.WriteLine($"Минимальная цена после скидки: {min4}");
    Console.WriteLine($"Максимальная цена после скидки: {max4}");


    Console.WriteLine("\n\nЗадание 5");
    Console.Write("Количество элементов: ");
    int N = Convert.ToInt32(Console.ReadLine());

    int[] numbers = new int[N];
    Console.WriteLine("Введите целые числа по одному на строку.");
    for (int i = 0; i < N; i++)
    {
      numbers[i] = Convert.ToInt32(Console.ReadLine());
    }

    int max5 = numbers[0];
    foreach (int elem in numbers)
    {
      if (elem > max5)
      {
        max5 = elem;
      }
    }

    Console.WriteLine($"Максимум: {max5}");
    Console.Write("Массив в обратном порядке: ");
    Array.Reverse(numbers);
    foreach (int elem in numbers)
    {
      Console.Write($"{elem} ");
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 6");
    Console.Write("Введите длину массива: ");
    int n6 = Convert.ToInt32(Console.ReadLine());

    int[] D = new int[n6];
    Console.WriteLine($"Введите {n6} целых чисел по одному на строку:");
    for (int i = 0; i < D.Length; i++)
    {
      D[i] = Convert.ToInt32(Console.ReadLine());
    }

    Console.Write("D = ");
    foreach (int elem in D)
    {
      Console.Write($"{elem} ");
    }
    Console.WriteLine();

    long sum6 = 0;
    for (int i = 1; i < D.Length; i += 2)
    {
      sum6 += D[i];
    }

    Console.WriteLine($"Сумма элементов с нечетными индексами: {sum6}");


    Console.WriteLine("\n\nЗадание 7");
    int[] num7 = { 4, 2, 4, 7, 2, 2, -3, 0, 9, 7, -3, 5, 0, 11, 6 };

    bool repeat7 = false;
    for (int i = 0; i < num7.Length; i++)
    {
      int a = Array.IndexOf(num7, num7[i]);
      int b = Array.LastIndexOf(num7, num7[i]);
      if (i == a && a < b)
      {
        if (!repeat7)
        {
          Console.Write("Повторяющиеся значения: ");
        }
        Console.Write($"{num7[i]} ");
        repeat7 = true;
      }
    }

    if (repeat7)
    {
      Console.WriteLine();
    }
    else
    {
      Console.WriteLine("Повторяющихся элементов нет.");
    }


    Console.WriteLine("\n\nЗадание 8");
    int[,] mat8 = { { 1, -2, 3, 0 }, { -2, -1, -10, -5 }, { 5, 4, 3, 2 } };
    long product8 = 1;
    bool positive8 = false;
    for (int i = 0; i < 3; i++)
    {
      int max8 = mat8[i, 0];
      for (int j = 0; j < 4; j++)
      {
        if (mat8[i, j] > 0)
        {
          product8 *= mat8[i, j];
          positive8 = true;
        }
        if (mat8[i, j] > max8)
        {
          max8 = mat8[i, j];
        }
      }
      Console.WriteLine($"Максимум в строке {i + 1}: {max8}");
    }

    if (positive8)
    {
      Console.WriteLine($"Произведение положительных элементов: {product8}");
    }
    else
    {
      Console.WriteLine("Положительных элементов нет.");
    }


    Console.WriteLine("\n\nЗадание 9");
    Console.Write("Введите количество строк n: ");
    int n9 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите количество столбцов m: ");
    int m9 = Convert.ToInt32(Console.ReadLine());

    int[,] mat9 = new int[n9, m9];
    Console.WriteLine("Введите элементы матрицы по строкам, по одному числу на строку ввода.");
    for (int i = 0; i < n9; i++)
    {
      for (int j = 0; j < m9; j++)
      {
        mat9[i, j] = Convert.ToInt32(Console.ReadLine());
      }
    }

    bool found9 = false;
    if (m9 >= 2)
    {
      for (int i = 0; i < n9; i++)
      {
        int step = mat9[i, 1] - mat9[i, 0];
        bool dec = step < 0;
        for (int j = 2; j < m9 && dec; j++)
        {
          if (mat9[i, j] - mat9[i, j - 1] != step)
          {
            dec = false;
          }
        }

        if (dec)
        {
          Console.WriteLine($"Строка {i + 1} равномерно убывает.");
          found9 = true;
        }
      }
    }

    if (!found9)
    {
      Console.WriteLine("Равномерно убывающих строк нет.");
    }


    Console.WriteLine("\n\nЗадание 10");
    int[,] mat10 =
    {
      { 1, 1, 2, -3, 0, 7 },
      { 7, 2, 1, 0, 1, -3 },
      { 1, 2, 2, -3, 0, 7 },
      { 0, -3, 1, 7, 2, 1 }
    };
    int n10 = mat10.GetUpperBound(0) + 1;
    int m10 = mat10.GetUpperBound(1) + 1;

    bool found10 = false;
    for (int first = 0; first < n10 - 1; first++)
    {
      for (int second = first + 1; second < n10; second++)
      {
        bool sameElements = true;
        for (int i = 0; i < m10; i++)
        {
          int countFirst = 0;
          int countSecond = 0;
          for (int j = 0; j < m10; j++)
          {
            if (mat10[first, j] == mat10[first, i])
            {
              countFirst++;
            }
            if (mat10[second, j] == mat10[first, i])
            {
              countSecond++;
            }
          }

          if (countFirst != countSecond)
          {
            sameElements = false;
            break;
          }
        }

        if (sameElements)
        {
          Console.WriteLine($"Строки {first + 1} и {second + 1} состоят из одинаковых элементов.");
          found10 = true;
        }
      }
    }

    if (!found10)
    {
      Console.WriteLine("Пар строк с одинаковыми элементами нет.");
    }


    Console.WriteLine("\n\nЗадание 11");
    int[,] matrix11 = { { 1, 2, 3, 10 }, { 2, 2, -4, 0 }, { 3, 2, 0, 0 } };
    int rows11 = matrix11.GetUpperBound(0) + 1;
    int columns11 = matrix11.GetUpperBound(1) + 1;

    bool found11 = false;
    for (int j = 0; j < columns11; j++)
    {
      long sum = 0;
      long product = 1;
      for (int i = 0; i < rows11; i++)
      {
        sum += matrix11[i, j];
        product *= matrix11[i, j];
      }

      if (sum > product)
      {
        Console.WriteLine($"В столбце {j + 1} сумма больше произведения.");
        found11 = true;
      }
    }

    if (!found11)
    {
      Console.WriteLine("Таких столбцов нет.");
    }


    Console.WriteLine("\n\nЗадание 12");
    int[,] mat12 =
    {
      { 100, 1, 7 },
      { 200, 500, 10 },
      { 1000, 15, 3000 }
    };
    int n12 = mat12.GetUpperBound(0) + 1;

    double sum12 = 0;
    double count12 = 0;
    for (int i = 0; i < n12; i++)
    {
      for (int j = i + 1; j < n12; j++)
      {
        sum12 += mat12[i, j];
        count12++;
      }
    }

    if (count12 == 0)
    {
      Console.WriteLine("Выше главной диагонали нет элементов.");
    }
    else
    {
      Console.WriteLine($"Среднее выше главной диагонали: {sum12 / count12:F5}");
    }


    Console.WriteLine("\n\nЗадание 13");
    int[,] mat13 =
    {
      { -8, -2, 0, 4, 7 },
      { -5, 1, 6, 3, 9 },
      { -3, 5, 2, 8, 11 },
      { 0, 6, 10, 12, 15 }
    };
    int n13 = mat13.GetUpperBound(0) + 1;
    int m13 = mat13.GetUpperBound(1) + 1;

    bool found13 = false;
    for (int i = 0; i < n13; i++)
    {
      int minRow = mat13[i, 0];
      int maxRow = mat13[i, 0];
      for (int j = 1; j < m13; j++)
      {
        if (mat13[i, j] < minRow)
        {
          minRow = mat13[i, j];
        }
        if (mat13[i, j] > maxRow)
        {
          maxRow = mat13[i, j];
        }
      }

      for (int j = 0; j < m13; j++)
      {
        int minCol = mat13[0, j];
        int maxCol = mat13[0, j];
        for (int k = 1; k < n13; k++)
        {
          if (mat13[k, j] < minCol)
          {
            minCol = mat13[k, j];
          }
          if (mat13[k, j] > maxCol)
          {
            maxCol = mat13[k, j];
          }
        }

        if (minRow == maxCol || maxRow == minCol)
        {
          Console.WriteLine($"Седловая точка: строка {i + 1}, столбец {j + 1}, значение {mat13[i, j]}.");
          found13 = true;
        }
      }
    }

    if (!found13)
    {
      Console.WriteLine("Седловых точек нет.");
    }


    Console.WriteLine("\n\nЗадание 14");
    int[,] mat14 =
    {
      { 8, 1, 6 },
      { 3, 5, 7 },
      { 4, 9, 2 }
    };
    int n14 = mat14.GetUpperBound(0) + 1;
    int m14 = mat14.GetUpperBound(1) + 1;

    if (n14 != m14)
    {
      Console.WriteLine("Матрица не является магическим квадратом, так как она не квадратная.");
    }
    else
    {
      long sumD1 = 0;
      long sumD2 = 0;
      for (int i = 0; i < n14; i++)
      {
        sumD1 += mat14[i, i];
        sumD2 += mat14[i, m14 - 1 - i];
      }

      bool magic = sumD1 == sumD2;
      if (magic)
      {
        for (int i = 0; i < n14 && magic; i++)
        {
          long sumRow = 0;
          long sumCol = 0;
          for (int j = 0; j < m14; j++)
          {
            sumRow += mat14[i, j];
            sumCol += mat14[j, i];
          }
          if (sumRow != sumD1 || sumCol != sumD2)
          {
            magic = false;
          }
        }
      }

      if (magic)
      {
        Console.WriteLine("Матрица является магическим квадратом.");
      }
      else
      {
        Console.WriteLine("Матрица не является магическим квадратом.");
      }
    }


    Console.WriteLine("\n\nЗадание 15");
    int[,] mat15 =
    {
      { 1, 2, 3, -4, 0 },
      { 4, 5, 9, 6, 8 },
      { -2, 7, 10, 11, 12 },
      { 13, 14, 15, 16, 20 }
    };
    int n15 = mat15.GetUpperBound(0) + 1;
    int m15 = mat15.GetUpperBound(1) + 1;

    int maxRow15 = 0;
    int maxCol15 = 0;
    for (int i = 0; i < n15; i++)
    {
      for (int j = 0; j < m15; j++)
      {
        if (mat15[i, j] > mat15[maxRow15, maxCol15])
        {
          maxRow15 = i;
          maxCol15 = j;
        }
      }
    }

    for (int j = 0; j < m15; j++)
    {
      int elem = mat15[0, j];
      mat15[0, j] = mat15[maxRow15, j];
      mat15[maxRow15, j] = elem;
    }
    for (int i = 0; i < n15; i++)
    {
      int elem = mat15[i, 0];
      mat15[i, 0] = mat15[i, maxCol15];
      mat15[i, maxCol15] = elem;
    }

    Console.WriteLine("Полученная матрица:");
    int printed15 = 0;
    foreach (int elem in mat15)
    {
      Console.Write($"{elem}\t");
      printed15++;
      if (printed15 % m15 == 0)
      {
        Console.WriteLine();
      }
    }


    Console.WriteLine("\n\nЗадание 16");
    int[,] mat16 =
    {
      { -2, 7, 0, 2, -7 },
      { -4, 5, 3, 4, -3 }
    };
    int n16 = mat16.GetUpperBound(0) + 1;
    int m16 = mat16.GetUpperBound(1) + 1;

    long[] sums16 = new long[m16];
    for (int j = 0; j < m16; j++)
    {
      bool exists16 = false;
      int max16 = mat16[0, j];
      for (int i = 0; i < n16; i++)
      {
        if (mat16[i, j] % 2 == 0)
        {
          sums16[j] += mat16[i, j];
          exists16 = true;
        }
        if (mat16[i, j] > max16)
        {
          max16 = mat16[i, j];
        }
      }
      if (!exists16)
      {
        sums16[j] = max16;
      }
    }

    for (int last = m16 - 1; last > 0; last--)
    {
      for (int j = 0; j < last; j++)
      {
        if (sums16[j] < sums16[j + 1])
        {
          long sum1 = sums16[j];
          sums16[j] = sums16[j + 1];
          sums16[j + 1] = sum1;
          for (int i = 0; i < n16; i++)
          {
            int elem = mat16[i, j];
            mat16[i, j] = mat16[i, j + 1];
            mat16[i, j + 1] = elem;
          }
        }
      }
    }

    Console.WriteLine("Полученная матрица:");
    int printed16 = 0;
    foreach (int elem in mat16)
    {
      Console.Write($"{elem}\t");
      printed16++;
      if (printed16 % m16 == 0)
      {
        Console.WriteLine();
      }
    }
  }
}
