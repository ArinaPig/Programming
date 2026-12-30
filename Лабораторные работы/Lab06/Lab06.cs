using System;

class Lab6
{
  static void Main()
  {
    Console.WriteLine("Задание 1");
    Console.Write("Введите размер матриц: ");
    int n = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Введите элементы матрицы A:");
    decimal[,] a = new decimal[n, n];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < n; j++)
      {
        Console.Write($"a[{i + 1}, {j + 1}] = ");
        a[i, j] = Convert.ToInt32(Console.ReadLine());
      }
    }
    Console.WriteLine("Введите элементы матрицы B:");
    decimal[,] b = new decimal[n, n];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < n; j++)
      {
        Console.Write($"a[{i + 1}, {j + 1}] = ");
        b[i, j] = Convert.ToInt32(Console.ReadLine());
      }
    }
    decimal[,] product = new decimal[n, n];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < n; j++)
      {
        for (int k = 0; k < n; k++)
        {
          product[i, j] += a[i, k] * b[k, j];
        }
      }
    }
    Console.WriteLine("Результат перемножения матриц:");
    for (int i = 0; i < product.GetLength(0); i++)
    {
      for (int j = 0; j < product.GetLength(1); j++)
      {
        Console.Write($"{product[i, j]} ");
      }
      Console.WriteLine();
    }


    Console.WriteLine("\n\nЗадание 2");
    Console.Write("Введите количество строк: ");
    n = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите количество столбцов: ");
    int m = Convert.ToInt32(Console.ReadLine());
    a = new decimal[n, m];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < m; j++)
      {
        Console.Write($"a[{i + 1}, {j + 1}] = ");
        a[i, j] = Convert.ToDecimal(Console.ReadLine());
      }
    }
    int maxRow = 0;
    decimal max = a[0, 0];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < m; j++)
      {
        if (a[i, j] > max)
        {
          max = a[i, j];
          maxRow = i;
        }
      }
    }
    for (int i = 0; i < n; i++)
    {
      if (i != maxRow)
      {
        for (int j = 0; j < m; j++)
        {
          a[i, j] -= a[maxRow, j];
        }
      }
    }
    Console.WriteLine("Результат вычитания:");
    for (int i = 0; i < a.GetLength(0); i++)
    {
      for (int j = 0; j < a.GetLength(1); j++)
      {
        Console.Write($"{a[i, j]} ");
      }
      Console.WriteLine();
    }


    Console.WriteLine("\n\nЗадание 3");
    Console.Write("Введите количество строк: ");
    n = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите количество столбцов: ");
    m = Convert.ToInt32(Console.ReadLine());
    a = new decimal[n, m];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < m; j++)
      {
        Console.Write($"a[{i + 1}, {j + 1}] = ");
        a[i, j] = Convert.ToDecimal(Console.ReadLine());
      }
    }
    Console.Write("Номера возрастающих столбцов: ");
    for (int j = 0; j < m; j++)
    {
      bool increasing = true;
      for (int i = 1; i < n; i++)
      {
        if (a[i, j] <= a[i - 1, j])
        {
          increasing = false;
          break;
        }
      }
      if (increasing)
      {
        Console.Write($"{j + 1} ");
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 4");
    Console.Write("Введите размер массива: ");
    n = Convert.ToInt32(Console.ReadLine());
    a = new decimal[n, n];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < n; j++)
      {
        Console.Write($"a[{i + 1}, {j + 1}] = ");
        a[i, j] = Convert.ToInt32(Console.ReadLine());
      }
    }
    decimal[] belowDiagonal = new decimal[n * (n - 1) / 2];
    int index = 0;
    for (int i = 1; i < n; i++)
    {
      for (int j = 0; j < i; j++)
      {
        belowDiagonal[index++] = a[i, j];
      }
    }
    Console.WriteLine($"Последовательность b: {string.Join(" ", belowDiagonal)}");
    Array.Sort(belowDiagonal);
    Console.WriteLine($"Три наименьших элемента: {belowDiagonal[0]} {belowDiagonal[1]} {belowDiagonal[2]}");


    Console.WriteLine("\n\nЗадание 5");
    Console.Write("Введите размер массива: ");
    n = Convert.ToInt32(Console.ReadLine());
    a = new decimal[n, n];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < n; j++)
      {
        Console.Write($"a[{i + 1}, {j + 1}] = ");
        a[i, j] = Convert.ToInt32(Console.ReadLine());
      }
    }
    int row = n / 2;
    int column = n / 2;
    int[] rowSteps = { 0, -1, 0, 1 };
    int[] columnSteps = { 1, 0, -1, 0 };
    int direction = 0;
    int length = 1;
    int printed = 1;
    Console.WriteLine("Обход по спирали:");
    Console.Write(a[row, column]);
    while (printed < a.Length)
    {
      for (int side = 0; side < 2; side++)
      {
        for (int step = 0; step < length; step++)
        {
          row += rowSteps[direction];
          column += columnSteps[direction];
          if (row >= 0 && row < n && column >= 0 && column < n)
          {
            Console.Write($" {a[row, column]}");
            printed++;
          }
        }
        direction = (direction + 1) % 4;
      }
      length++;
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 6");
    Console.Write("Введите размер матрицы: ");
    n = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите сторону малого квадрата: ");
    int size = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Количество квадратов на главной диагонали: {1 + (n - 1) / size}");


    Console.WriteLine("\n\nЗадание 7");
    Console.Write("Введите размер матрицы: ");
    n = Convert.ToInt32(Console.ReadLine());
    a = new decimal[n, n];
    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < n; j++)
      {
        Console.Write($"a[{i + 1}, {j + 1}] = ");
        a[i, j] = Convert.ToDecimal(Console.ReadLine());
      }
    }
    decimal previousPivot = 1;
    int sign = 1;
    for (int k = 0; k < n; k++)
    {
      int pivotRow = k;
      for (int i = k + 1; i < n; i++)
      {
        if (Math.Abs(a[i, k]) > Math.Abs(a[pivotRow, k]))
        {
          pivotRow = i;
        }
      }
      if (a[pivotRow, k] == 0)
      {
        previousPivot = 0;
        break;
      }
      if (pivotRow != k)
      {
        for (int j = k; j < n; j++)
        {
          (a[k, j], a[pivotRow, j]) = (a[pivotRow, j], a[k, j]);
        }
        sign = -sign;
      }

      decimal pivot = a[k, k];
      for (int i = k + 1; i < n; i++)
      {
        for (int j = k + 1; j < n; j++)
        {
          a[i, j] = (pivot * a[i, j] - a[i, k] * a[k, j]) / previousPivot;
        }
        a[i, k] = 0;
      }
      previousPivot = pivot;
    }
    Console.WriteLine($"Определитель: {sign * previousPivot:G29}");


    Console.WriteLine("\n\nЗадание 8");
    decimal[,] system =
    {
      { 1.84m, 2.25m, 2.53m, -6.09m },
      { 2.32m, 2.60m, 2.82m, -6.98m },
      { 1.86m, 2.06m, 2.24m, -5.52m }
    };

    n = system.GetLength(0);
    previousPivot = 1;
    for (int k = 0; k < n; k++)
    {
      int pivotRow = k;
      for (int i = k + 1; i < n; i++)
      {
        if (Math.Abs(system[i, k]) > Math.Abs(system[pivotRow, k]))
        {
          pivotRow = i;
        }
      }
      if (system[pivotRow, k] == 0)
      {
        previousPivot = 0;
        break;
      }
      if (pivotRow != k)
      {
        for (int j = k; j <= n; j++)
        {
          (system[k, j], system[pivotRow, j]) = (system[pivotRow, j], system[k, j]);
        }
      }

      decimal pivot = system[k, k];
      for (int i = k + 1; i < n; i++)
      {
        for (int j = k + 1; j <= n; j++)
        {
          system[i, j] = (pivot * system[i, j] - system[i, k] * system[k, j]) / previousPivot;
        }
        system[i, k] = 0;
      }
      previousPivot = pivot;
    }

    if (previousPivot == 0)
    {
      Console.WriteLine("Система не имеет единственного решения.");
      return;
    }

    decimal[] solution = new decimal[n];
    for (int i = n - 1; i >= 0; i--)
    {
      solution[i] = system[i, n];
      for (int j = i + 1; j < n; j++)
      {
        solution[i] -= system[i, j] * solution[j];
      }
      solution[i] /= system[i, i];
    }
    Console.WriteLine("Решение системы:");
    for (int i = 0; i < n; i++)
    {
      Console.WriteLine($"x{i + 1} = {solution[i]:0.##########}");
    }
  }
}
