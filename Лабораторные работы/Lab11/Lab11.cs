using System;

class Lab11
{
  static void Main()
  {
    Console.WriteLine("Задание 1");
    int n = ReadNumber("Введите n: ", 0, 20);
    Console.WriteLine($"{n}! = {Factorial(n)}");

    static long Factorial(int n)
    {
      if (n == 0)
      {
        return 1;
      }
      return n * Factorial(n - 1);
    }


    Console.WriteLine("\n\nЗадание 2");
    n = ReadNumber("Введите номер элемента n: ", 0, 93);
    Console.WriteLine($"f{n} = {Fib(n, 0, 1)}");

    static long Fib(int n, long a, long b)
    {
      if (n == 0 || n == 1)
      {
        return a;
      }
      if (n == 2)
      {
        return b;
      }
      return Fib(n - 1, b, a + b);
    }


    Console.WriteLine("\n\nЗадание 3");
    Console.Write("Введите строку: ");
    var s = Console.ReadLine();
    if (s == null)
    {
      s = "";
    }
    Console.WriteLine($"Обратная строка: {Reverse(s, s.Length - 1)}");

    static string Reverse(string s, int i)
    {
      if (i < 0)
      {
        return "";
      }
      return s[i] + Reverse(s, i - 1);
    }


    Console.WriteLine("\n\nЗадание 4");
    n = ReadNumber("Введите количество номиналов: ", 0, int.MaxValue);
    int[] coins = new int[n];
    for (int i = 0; i < n; i++)
    {
      coins[i] = ReadNumber($"Номинал {i + 1}: ", 1, int.MaxValue);
    }
    coins = Unique(coins);
    int sum = ReadNumber("Введите сумму S: ", 0, int.MaxValue);
    Console.WriteLine($"Количество способов: {Ways(coins, 0, sum)}");

    static long Ways(int[] coins, int i, int sum)
    {
      if (sum == 0)
      {
        return 1;
      }
      if (i == coins.Length)
      {
        return 0;
      }
      if (i == coins.Length - 1)
      {
        if (sum % coins[i] == 0)
        {
          return 1;
        }
        return 0;
      }

      long count = 0;
      for (int rest = sum; rest >= 0; rest -= coins[i])
      {
        count += Ways(coins, i + 1, rest);
      }
      return count;
    }


    Console.WriteLine("\n\nЗадание 5");
    Console.Write("Введите целое число: ");
    long x = Convert.ToInt32(Console.ReadLine());
    if (x < 0)
    {
      x = -x;
    }
    Console.WriteLine($"Сумма цифр: {SumDigits(x)}");

    static int SumDigits(long n)
    {
      if (n == 0)
      {
        return 0;
      }
      return (int)(n % 10) + SumDigits(n / 10);
    }


    Console.WriteLine("\n\nЗадание 6");
    Console.Write("Введите целое число: ");
    x = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Двоичная запись: {ToBinary(x)}");

    static string ToBinary(long n)
    {
      if (n < 0)
      {
        return "-" + ToBinary(-n);
      }
      if (n < 2)
      {
        return $"{n}";
      }
      return ToBinary(n / 2) + $"{n % 2}";
    }


    Console.WriteLine("\n\nЗадание 7");
    Console.Write("Введите первое число: ");
    long a = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите второе число: ");
    long b = Convert.ToInt32(Console.ReadLine());
    if (a < 0)
    {
      a = -a;
    }
    if (b < 0)
    {
      b = -b;
    }
    Console.WriteLine($"НОД: {Gcd(a, b)}");

    static long Gcd(long a, long b)
    {
      if (b == 0)
      {
        return a;
      }
      return Gcd(b, a % b);
    }


    Console.WriteLine("\n\nЗадание 8");
    n = ReadNumber("Введите размер массива: ", 0, int.MaxValue);
    int[] a8 = ReadArray(n);
    Array.Sort(a8);
    Console.Write("Отсортированный массив: ");
    foreach (int elem in a8)
    {
      Console.Write($"{elem} ");
    }
    Console.WriteLine();
    Console.Write("Введите число для поиска: ");
    int k = Convert.ToInt32(Console.ReadLine());
    int index = Search(a8, k, 0, a8.Length - 1);
    Console.WriteLine($"Индекс найденного элемента (-1, если его нет): {index}");

    static int Search(int[] a, int k, int left, int right)
    {
      if (left > right)
      {
        return -1;
      }
      int mid = left + (right - left) / 2;
      if (a[mid] == k)
      {
        return mid;
      }
      if (k < a[mid])
      {
        return Search(a, k, left, mid - 1);
      }
      return Search(a, k, mid + 1, right);
    }


    Console.WriteLine("\n\nЗадание 9");
    n = ReadNumber("Введите размер массива: ", 0, 20);
    int[] a9 = Unique(ReadArray(n));
    int[][] sets = Subsets(a9, a9.Length);
    Console.WriteLine("Все подмножества:");
    foreach (int[] set in sets)
    {
      Console.Write("{");
      for (int i = 0; i < set.Length; i++)
      {
        if (i > 0)
        {
          Console.Write(", ");
        }
        Console.Write(set[i]);
      }
      Console.WriteLine("}");
    }

    static int[][] Subsets(int[] a, int n)
    {
      if (n == 0)
      {
        return new int[][] { new int[0] };
      }

      int[][] old = Subsets(a, n - 1);
      int[][] sets = new int[old.Length * 2][];
      for (int i = 0; i < old.Length; i++)
      {
        sets[i] = old[i];
        int len = old[i].Length;
        int[] set = new int[len + 1];
        Array.Copy(old[i], 0, set, 0, len);
        set[len] = a[n - 1];
        sets[i + old.Length] = set;
      }
      return sets;
    }
  }

  static int ReadNumber(string text, int min, int max)
  {
    int n;
    do
    {
      Console.Write(text);
      n = Convert.ToInt32(Console.ReadLine());
      if (n < min || n > max)
      {
        Console.WriteLine($"Введите число от {min} до {max}.");
      }
    } while (n < min || n > max);
    return n;
  }

  static int[] ReadArray(int n)
  {
    int[] a = new int[n];
    for (int i = 0; i < n; i++)
    {
      Console.Write($"a[{i}] = ");
      a[i] = Convert.ToInt32(Console.ReadLine());
    }
    return a;
  }

  static int[] Unique(int[] a)
  {
    int[] b = new int[a.Length];
    int n = 0;
    for (int i = 0; i < a.Length; i++)
    {
      if (Array.IndexOf(a, a[i]) == i)
      {
        b[n] = a[i];
        n++;
      }
    }
    Array.Resize(ref b, n);
    return b;
  }
}
