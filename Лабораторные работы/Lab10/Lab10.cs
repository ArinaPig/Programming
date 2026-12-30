using System;

class Lab10
{
  static void Main()
  {
    Console.WriteLine("Задание 1");
    int a = ReadInt("Введите первое число: ");
    int b = ReadInt("Введите второе число: ");
    Console.WriteLine($"Сумма: {Sum(a, b)}");

    static long Sum(int a, int b)
    {
      return (long)a + b;
    }

    static int ReadInt(string prompt)
    {
      Console.Write(prompt);
      return Convert.ToInt32(Console.ReadLine());
    }


    Console.WriteLine("\n\nЗадание 2");
    a = ReadInt("Введите целое число: ");
    Console.WriteLine($"Число чётное: {IsEven(a)}");

    static bool IsEven(int number)
    {
      return number % 2 == 0;
    }


    Console.WriteLine("\n\nЗадание 3");
    int n = ReadInt("Введите количество строк: ");
    string[] words = ReadStrings(n);
    Console.WriteLine($"Сцепление строк: {JoinStrings(words)}");

    static string JoinStrings(params string[] values)
    {
      return string.Concat(values);
    }

    static string[] ReadStrings(int n)
    {
      string[] values = new string[n];
      for (int i = 0; i < n; i++)
      {
        Console.Write($"Введите строку {i + 1}: ");
        values[i] = Console.ReadLine()!;
      }
      return values;
    }


    Console.WriteLine("\n\nЗадание 4");
    a = ReadInt("Введите a: ");
    b = ReadInt("Введите b: ");
    Swap(ref a, ref b);
    Console.WriteLine($"После обмена: a = {a}, b = {b}");

    static void Swap(ref int a, ref int b)
    {
      int temp = a;
      a = b;
      b = temp;
    }


    Console.WriteLine("\n\nЗадание 5");
    a = ReadInt("Введите делимое: ");
    b = ReadInt("Введите делитель: ");
    if (b == 0)
    {
      Console.WriteLine("На ноль делить нельзя.");
    }
    else
    {
      long quotient = Divide(a, b, out int remainder);
      Console.WriteLine($"Частное: {quotient}");
      Console.WriteLine($"Остаток: {remainder}");
    }

    static long Divide(int a, int b, out int remainder)
    {
      remainder = (int)((long)a % b);
      return (long)a / b;
    }


    Console.WriteLine("\n\nЗадание 6");
    n = ReadInt("Введите количество чисел: ");
    int[] numbers = ReadArray(n);
    Console.WriteLine($"Сумма: {SumNumbers(numbers)}");

    static long SumNumbers(params int[] values)
    {
      long sum = 0;
      foreach (int value in values)
      {
        sum += value;
      }
      return sum;
    }

    static int[] ReadArray(int n)
    {
      int[] values = new int[n];
      for (int i = 0; i < n; i++)
      {
        values[i] = ReadInt($"Введите число {i + 1}: ");
      }
      return values;
    }


    Console.WriteLine("\n\nЗадание 7");
    Console.Write("Введите первое число: ");
    double first = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите второе число: ");
    double second = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите оператор (+, -, *, /): ");
    char operation = Convert.ToChar(Console.ReadLine()!);
    if (operation == '/' && second == 0)
    {
      Console.WriteLine("На ноль делить нельзя.");
    }
    else
    {
      Console.WriteLine($"Результат: {Calculate(first, second, operation)}");
    }

    static double Calculate(double a, double b, char operation)
    {
      switch (operation)
      {
        case '+':
          return a + b;
        case '-':
          return a - b;
        case '*':
          return a * b;
        case '/':
          return a / b;
        default:
          Console.WriteLine("Неверный оператор.");
          return 0;
      }
    }


    Console.WriteLine("\n\nЗадание 8");
    n = ReadInt("Введите n: ");
    Console.WriteLine($"Итеративно: {FactorialIterative(n)}");
    Console.WriteLine($"Рекурсивно: {FactorialRecursive(n)}");

    static long FactorialIterative(int n)
    {
      long product = 1;
      for (int i = 2; i <= n; i++)
      {
        product *= i;
      }
      return product;
    }

    static long FactorialRecursive(int n)
    {
      if (n <= 1)
      {
        return 1;
      }
      return n * FactorialRecursive(n - 1);
    }


    Console.WriteLine("\n\nЗадание 9");
    Console.Write("Введите строку: ");
    string s = Console.ReadLine()!;
    Console.WriteLine($"Количество гласных: {CountVowels(s)}");

    static int CountVowels(string text)
    {
      const string vowels = "аеёиоуыэюяaeiou";
      int count = 0;
      foreach (char c in text)
      {
        if (vowels.Contains(char.ToLowerInvariant(c)))
        {
          count++;
        }
      }
      return count;
    }


    Console.WriteLine("\n\nЗадание 10");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    Console.Write("Введите подстроку: ");
    string substring = Console.ReadLine()!;
    Console.WriteLine($"Индекс: {FindSubstring(s, substring)}");

    static int FindSubstring(string text, string substring)
    {
      for (int i = 0; i <= text.Length - substring.Length; i++)
      {
        int j = 0;
        while (j < substring.Length && text[i + j] == substring[j])
        {
          j++;
        }
        if (j == substring.Length)
        {
          return i;
        }
      }
      return -1;
    }


    Console.WriteLine("\n\nЗадание 11");
    Console.Write("Введите предложение: ");
    s = Console.ReadLine()!;
    Console.WriteLine($"Обратный порядок слов: {ReverseWords(s)}");

    static string ReverseWords(string text)
    {
      string[] words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
      Array.Reverse(words);
      return string.Join(" ", words);
    }


    Console.WriteLine("\n\nЗадание 12");
    n = ReadInt("Введите номер числа Фибоначчи: ");
    Console.WriteLine($"Итеративно: {FibonacciIterative(n)}");
    Console.WriteLine($"Рекурсивно: {FibonacciRecursive(n, 0, 1)}");

    static long FibonacciIterative(int n)
    {
      if (n == 0)
      {
        return 0;
      }
      long previous = 0;
      long current = 1;
      for (int i = 1; i < n; i++)
      {
        (previous, current) = (current, previous + current);
      }
      return current;
    }

    static long FibonacciRecursive(int n, long previous, long current)
    {
      if (n == 0)
      {
        return previous;
      }
      if (n == 1)
      {
        return current;
      }
      return FibonacciRecursive(n - 1, current, previous + current);
    }


    Console.WriteLine("\n\nЗадание 13");
    n = ReadInt("Введите количество элементов: ");
    numbers = ReadArray(n);
    Console.WriteLine($"Массив без повторений: {string.Join(" ", Unique(numbers))}");

    static int[] Unique(int[] values)
    {
      int[] unique = new int[values.Length];
      int count = 0;
      for (int i = 0; i < values.Length; i++)
      {
        if (Array.IndexOf(values, values[i]) == i)
        {
          unique[count++] = values[i];
        }
      }
      Array.Resize(ref unique, count);
      return unique;
    }


    Console.WriteLine("\n\nЗадание 14");
    n = ReadInt("Введите количество строк: ");
    words = ReadStrings(n);
    Console.WriteLine($"Самый длинный общий префикс: {CommonPrefix(words)}");

    static string CommonPrefix(string[] values)
    {
      if (values.Length == 0)
      {
        return "";
      }

      int length = values[0].Length;
      for (int i = 1; i < values.Length; i++)
      {
        int j = 0;
        while (j < length && j < values[i].Length && values[i][j] == values[0][j])
        {
          j++;
        }
        length = j;
      }
      return values[0].Substring(0, length);
    }


    Console.WriteLine("\n\nЗадание 15");
    Console.Write("Введите первую строку: ");
    string s1 = Console.ReadLine()!;
    Console.Write("Введите вторую строку: ");
    string s2 = Console.ReadLine()!;
    Console.WriteLine(AreAnagrams(s1, s2) ? "Это анаграммы." : "Это не анаграммы.");

    static bool AreAnagrams(string first, string second)
    {
      char[] a = Letters(first);
      char[] b = Letters(second);
      if (a.Length != b.Length)
      {
        return false;
      }

      Array.Sort(a);
      Array.Sort(b);
      for (int i = 0; i < a.Length; i++)
      {
        if (a[i] != b[i])
        {
          return false;
        }
      }
      return true;
    }

    static char[] Letters(string text)
    {
      char[] letters = new char[text.Length];
      int count = 0;
      foreach (char c in text)
      {
        if (char.IsLetter(c))
        {
          letters[count++] = char.ToLowerInvariant(c);
        }
      }
      Array.Resize(ref letters, count);
      return letters;
    }


    Console.WriteLine("\n\nЗадание 16");
    long value = ReadInt("Введите целое число: ");
    Console.WriteLine($"Сумма цифр: {SumDigits(Math.Abs(value))}");

    static int SumDigits(long number)
    {
      if (number < 10)
      {
        return (int)number;
      }
      return (int)(number % 10) + SumDigits(number / 10);
    }
  }
}
