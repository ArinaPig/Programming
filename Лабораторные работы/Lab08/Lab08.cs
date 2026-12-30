using System;

class Lab8
{
  static void Main()
  {
    Console.WriteLine("Задание 1");
    Console.Write("Введите строку: ");
    string s = Console.ReadLine()!;
    int count = 0;
    foreach (char c in s)
    {
      if (c == 't')
      {
        count++;
      }
    }
    Console.WriteLine($"Количество букв t: {count}");


    Console.WriteLine("\n\nЗадание 2");
    Console.Write("Введите строку с круглыми скобками: ");
    s = Console.ReadLine()!;
    int start = s.IndexOf('(');
    int end = s.LastIndexOf(')');
    Console.WriteLine($"Внутри скобок: {s.Substring(start + 1, end - start - 1)}");


    Console.WriteLine("\n\nЗадание 3");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    char[] separators = { ' ', '\t', ',', '.', '!', '?', ':', ';', '(', ')', '"', '«', '»' };
    Console.Write("Слова на x: ");
    foreach (string word in s.Split(separators, StringSplitOptions.RemoveEmptyEntries))
    {
      if (word.EndsWith('x'))
      {
        Console.Write(word + " ");
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 4");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    Console.Write("Слова, начинающиеся на а или оканчивающиеся на y: ");
    foreach (string word in s.Split(separators, StringSplitOptions.RemoveEmptyEntries))
    {
      if (word.StartsWith('а') || word.StartsWith('a') || word.EndsWith('y'))
      {
        Console.Write(word + " ");
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 5");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    count = 0;
    int longest = 0;
    foreach (char c in s)
    {
      if (c == 'n')
      {
        count++;
        longest = Math.Max(longest, count);
      }
      else
      {
        count = 0;
      }
    }
    Console.WriteLine($"Самая длинная последовательность n: {longest}");
    Console.WriteLine($"Изменённая строка: {s.Replace('!', '.')}");


    Console.WriteLine("\n\nЗадание 6");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    Console.Write("Введите искомое слово: ");
    string search = (Console.ReadLine()!).Trim();
    count = 0;
    foreach (string word in s.Split(separators, StringSplitOptions.RemoveEmptyEntries))
    {
      if (word == search)
      {
        count++;
      }
    }
    Console.WriteLine($"Количество вхождений слова «{search}»: {count}");


    Console.WriteLine("\n\nЗадание 7");
    Console.Write("Введите строку из 20 символов: ");
    s = Console.ReadLine()!;
    Console.Write("Строчные латинские буквы: ");
    foreach (char c in s)
    {
      if (c >= 'a' && c <= 'z')
      {
        Console.Write(c);
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 8");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    int countA = 0;
    int countB = 0;
    foreach (char c in s)
    {
      if (c == 'a')
      {
        countA++;
      }
      if (c == 'b')
      {
        countB++;
      }
    }
    Console.WriteLine($"Количество букв a: {countA}");
    Console.WriteLine($"Количество букв b: {countB}");


    Console.WriteLine("\n\nЗадание 9");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    int index = s.IndexOf('y');
    Console.WriteLine($"Порядковый номер символа y: {index + 1}");


    Console.WriteLine("\n\nЗадание 10");
    Console.Write("Введите строку из 100 символов: ");
    s = Console.ReadLine()!;
    Console.Write("Различные строчные буквы: ");
    for (char c = 'a'; c <= 'z'; c++)
    {
      if (s.Contains(c))
      {
        Console.Write(c + " ");
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 11");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    bool palindrome = true;
    for (int i = 0; i < s.Length / 2; i++)
    {
      if (s[i] != s[s.Length - 1 - i])
      {
        palindrome = false;
        break;
      }
    }
    Console.WriteLine(palindrome ? "Строка симметрична." : "Строка несимметрична.");


    Console.WriteLine("\n\nЗадание 12");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    Console.Write("Строка после удаления: ");
    for (int i = 0; i < s.Length; i++)
    {
      if (i == 0 || s[i] != 'b' || (s[i - 1] != 'c' && s[i - 1] != 'с'))
      {
        Console.Write(s[i]);
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 13");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    const string vowels = "аеёиоуыэюяaeiouy";
    Console.Write("Позиции гласных: ");
    for (int i = 0; i < s.Length; i++)
    {
      if (vowels.Contains(char.ToLowerInvariant(s[i])))
      {
        Console.Write($"{i + 1} ");
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 14");
    Console.Write("Введите строку из 60 символов: ");
    s = Console.ReadLine()!;
    string result = "";
    foreach (char c in s)
    {
      if (!result.Contains(c))
      {
        result += c;
      }
    }
    Console.WriteLine($"Строка без повторений: {result}");


    Console.WriteLine("\n\nЗадание 15");
    Console.Write("Введите строку с точкой в конце: ");
    s = Console.ReadLine()!;
    string[] words = s.TrimEnd().TrimEnd('.').Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    count = 0;
    foreach (string word in words)
    {
      if (word.Length % 2 == 0)
      {
        count++;
      }
    }
    Console.WriteLine($"Количество слов чётной длины: {count}");


    Console.WriteLine("\n\nЗадание 16");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    words = s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    if (words.Length > 1)
    {
      int firstStart = s.IndexOf(words[0], StringComparison.Ordinal);
      int firstEnd = firstStart + words[0].Length;
      int lastStart = s.LastIndexOf(words[^1], StringComparison.Ordinal);
      int lastEnd = lastStart + words[^1].Length;
      s = s[..firstStart] + words[^1] + s[firstEnd..lastStart] + words[0] + s[lastEnd..];
    }
    Console.WriteLine($"Строка после перестановки: {s}");


    Console.WriteLine("\n\nЗадание 17");
    Console.Write("Введите слова через запятую с точкой в конце: ");
    s = Console.ReadLine()!;
    words = s.TrimEnd().TrimEnd('.').Split(',', StringSplitOptions.TrimEntries);
    Array.Reverse(words);
    Console.WriteLine(string.Join(", ", words) + ".");


    Console.WriteLine("\n\nЗадание 18");
    Console.Write("Введите запись числа: ");
    s = Console.ReadLine()!;
    bool binary = s.Length > 0;
    bool decimalNumber = s.Length > 0;
    bool hexadecimal = s.Length > 0;
    foreach (char c in s)
    {
      bool digit = c >= '0' && c <= '9';
      bool hexLetter = "abcdefABCDEF".Contains(c);
      binary &= c == '0' || c == '1';
      decimalNumber &= digit;
      hexadecimal &= digit || hexLetter;
    }
    if (binary)
    {
      Console.WriteLine("Двоичное число.");
    }
    else if (decimalNumber)
    {
      Console.WriteLine("Десятичное число.");
    }
    else if (hexadecimal)
    {
      Console.WriteLine("Шестнадцатеричное число.");
    }
    else
    {
      Console.WriteLine("Это не запись числа.");
    }


    Console.WriteLine("\n\nЗадание 19");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    words = s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    Console.Write("Слова-палиндромы: ");
    foreach (string word in words)
    {
      palindrome = true;
      for (int i = 0; i < word.Length / 2; i++)
      {
        if (word[i] != word[word.Length - 1 - i])
        {
          palindrome = false;
          break;
        }
      }
      if (palindrome)
      {
        Console.Write(word + " ");
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 20");
    Console.Write("Введите строку: ");
    s = Console.ReadLine()!;
    Console.Write("Введите сдвиг N: ");
    int shift = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("1 — шифрование, 2 — дешифрование");
    Console.Write("Введите номер действия: ");
    int choice = Convert.ToInt32(Console.ReadLine());
    long offset = choice == 1 ? shift : -(long)shift;
    char[] shifted = s.ToCharArray();
    for (int i = 0; i < shifted.Length; i++)
    {
      if (char.IsLetter(shifted[i]))
      {
        shifted[i] = (char)(shifted[i] + offset);
      }
    }
    Console.WriteLine($"Результат: {new string(shifted)}");


    Console.WriteLine("\n\nЗадание 21");
    Console.Write("Введите слова через запятую с точкой в конце: ");
    s = Console.ReadLine()!;
    words = s.TrimEnd().TrimEnd('.').Split(',', StringSplitOptions.TrimEntries);
    Console.Write("Слова с одинаковыми соседями: ");
    for (int i = 1; i < words.Length - 1; i++)
    {
      if (words[i - 1] == words[i + 1])
      {
        Console.Write(words[i] + " ");
      }
    }
    Console.WriteLine();
  }
}
