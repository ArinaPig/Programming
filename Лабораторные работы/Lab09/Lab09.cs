using System;

class Lab9
{
  static void Main()
  {
    Console.Write("Введите количество строк массива: ");
    int n = Convert.ToInt32(Console.ReadLine());
    string[] a = new string[n];
    for (int i = 0; i < n; i++)
    {
      Console.Write($"a[{i}] = ");
      a[i] = Console.ReadLine();
    }


    Console.WriteLine("\n\nЗадание 1");
    string[] Upper_a = new string[n];
    for (int i = 0; i < n; i++)
    {
      Upper_a[i] = a[i].ToUpper();
      Console.WriteLine(Upper_a[i]);
    }


    Console.WriteLine("\n\nЗадание 2");
    int min_i = 0;
    int max_i = 0;
    for (int i = 1; i < n; i++)
    {
      if (a[i].Length < a[min_i].Length)
      {
        min_i = i;
      }
      if (a[i].Length > a[max_i].Length)
      {
        max_i = i;
      }
    }
    Console.WriteLine($"Строка с минимальной длиной: a[{min_i}] = {a[min_i]}");
    Console.WriteLine($"Строка с максимальной длиной: a[{max_i}] = {a[max_i]}");


    Console.WriteLine("\n\nЗадание 3");
    Console.Write("Введите символ: ");
    char symbol = Convert.ToChar(Console.ReadLine());
    foreach (string str in a)
    {
      if (str.Length > 0 && str[0] == symbol)
      {
        Console.WriteLine(str);
      }
    }


    Console.WriteLine("\n\nЗадание 4");
    Console.Write("Введите строку: ");
    string search = Console.ReadLine();
    int count4 = 0;
    foreach (string str in Upper_a)
    {
      if (str == search.ToUpper())
      {
        count4++;
      }
    }
    Console.WriteLine($"Ответ: {count4}");


    Console.WriteLine("\n\nЗадание 5");
    Console.Write("Введите разделитель: ");
    string sep = Console.ReadLine();
    string str5 = string.Join(sep, a);
    for (int i = 0; a[i] == ""; i++)
    {
      str5 = str5.Substring(sep.Length);
    }
    for (int i = a.Length - 1; a[i] == ""; i--)
    {
      str5 = str5.Substring(0, str5.Length - sep.Length);
    }
    Console.WriteLine(str5);


    Console.WriteLine("\n\nЗадание 6");
    string[] new_a = new string[n];
    int count6 = 0;
    for (int i = 0; i < n; i++)
    {
      if (Array.IndexOf(Upper_a, Upper_a[i]) == i)
      {
        new_a[count6] = a[i];
        count6++;
      }
    }
    Array.Resize(ref new_a, count6);
    Console.WriteLine(string.Join(" ", new_a));


    Console.WriteLine("\n\nЗадание 7");
    Console.Write("Введите количество слов: ");
    int n7 = Convert.ToInt32(Console.ReadLine());
    string[] words = new string[n7];
    for (int i = 0; i < words.Length; i++)
    {
      Console.Write($"words[{i}] = ");
      string word = Console.ReadLine();
      words[i] = word.ToLower();
    }
    Array.Sort(words);
    int count7 = 0;
    for (int i = 0; i < words.Length; i++)
    {
      count7++;
      if (i == words.Length - 1 || words[i] != words[i + 1])
      {
        Console.WriteLine($"Слово {words[i]} повторяется {count7} раз");
        count7 = 0;
      }
    }


    Console.WriteLine("\n\nЗадание 8");
    string[] a8 = new string[n];
    Array.Copy(a, a8, n);
    for (int i = 0; i < n; i++)
    {
      for (int j = i + 1; j < n; j++)
      {
        if (a8[i].Length > a8[j].Length)
        {
          string temp = a8[i];
          a8[i] = a8[j];
          a8[j] = temp;
        }
      }
    }
    Console.WriteLine($"После сортировки по длине: {string.Join(" ", a8)}");

    for (int i = 0; i < n; i++)
    {
      for (int j = i + 1; j < n; j++)
      {
        if (a8[i].Length == a8[j].Length && string.Compare(a8[i], a8[j]) > 0)
        {
          string temp = a8[i];
          a8[i] = a8[j];
          a8[j] = temp;
        }
      }
    }
    Console.WriteLine($"После сортировки по длине и алфавиту: {string.Join(" ", a8)}");


    Console.WriteLine("\n\nЗадание 9");
    Console.Write("Введите N (количество слов массива): ");
    int n9 = Convert.ToInt32(Console.ReadLine());
    string[] a9 = new string[n9];
    for (int i = 0; i < n9; i++)
    {
      Console.Write($"a9[{i}] = ");
      a9[i] = Console.ReadLine();
    }

    Console.Write("Введите K (количество различных обязательных слов): ");
    int k9 = Convert.ToInt32(Console.ReadLine());
    string[] words9 = new string[k9];
    for (int i = 0; i < k9; i++)
    {
      Console.Write($"words9[{i}] = ");
      words9[i] = Console.ReadLine();
    }
    int[] counts = new int[k9];
    int found = 0;
    int left = 0;
    int minLength = -1;
    for (int right = 0; right < a9.Length; right++)
    {
      int index = Array.IndexOf(words9, a9[right]);
      if (index != -1)
      {
        counts[index]++;
        if (counts[index] == 1)
        {
          found++;
        }
      }


      while (found == k9)
      {
        int length = right - left + 1;
        if (minLength == -1 || length < minLength)
        {
          minLength = length;
        }
        index = Array.IndexOf(words9, a9[left]);
        if (index != -1)
        {
          counts[index]--;
          if (counts[index] == 0)
          {
            found--;
          }
        }
        left++;
      }
    }
    Console.WriteLine($"Минимальная длина участка: {minLength}");


    Console.WriteLine("\n\nЗадание 10");
    Console.Write("Введите строку: ");
    string text10 = Console.ReadLine();
    Console.Write("Введите сдвиг: ");
    int shift = Convert.ToInt32(Console.ReadLine());
    string[] alphabets = {
      "abcdefghijklmnopqrstuvwxyz", "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
      "абвгдеёжзийклмнопрстуфхцчшщъыьэюя", "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ"
    };
    string encrypted = "";
    string decrypted = "";
    foreach (char c in text10)
    {
      char code = c;
      char original = c;
      foreach (string alphabet in alphabets)
      {
        int index = alphabet.IndexOf(c);
        if (index != -1)
        {
          int length = alphabet.Length;
          int step = shift % length;
          code = alphabet[(index + step + length) % length];
          original = alphabet[(alphabet.IndexOf(code) - step + length) % length];
          break;
        }
      }
      encrypted += code;
      decrypted += original;
    }
    Console.WriteLine($"Зашифрованная строка: {encrypted}");
    Console.WriteLine($"Расшифрованная строка: {decrypted}");


    Console.WriteLine("\n\nЗадание 11");
    Console.Write("Введите строку: ");
    string text11 = Console.ReadLine();
    int letters = 0;
    int digits = 0;
    int spaces = 0;
    int other = 0;
    foreach (char c in text11)
    {
      if (char.IsLetter(c) && ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
      {
        letters++;
      }
      else if (char.IsDigit(c))
      {
        digits++;
      }
      else if (char.IsWhiteSpace(c))
      {
        spaces++;
      }
      else
      {
        other++;
      }
    }
    Console.WriteLine($"Латинских букв: {letters}");
    Console.WriteLine($"Цифр: {digits}");
    Console.WriteLine($"Пробельных символов: {spaces}");
    Console.WriteLine($"Остальных символов: {other}");


    Console.WriteLine("\n\nЗадание 12");
    Console.Write("Введите последовательность круглых скобок: ");
    string brackets = Console.ReadLine();
    int open = 0;
    int missing = 0;
    foreach (char c in brackets)
    {
      if (c == '(')
      {
        open++;
      }
      else if (open > 0)
      {
        open--;
      }
      else
      {
        missing++;
      }
    }
    Console.WriteLine($"Нужно вставить скобок: {missing + open}");


    Console.WriteLine("\n\nЗадание 13");
    Console.Write("Введите количество студентов: ");
    int m = Convert.ToInt32(Console.ReadLine());
    string[] students = new string[m];
    int total = 0;
    for (int i = 0; i < m; i++)
    {
      Console.Write($"Введите ФИО студента {i + 1}: ");
      students[i] = Console.ReadLine();
      total += students[i].Length;
    }
    Console.WriteLine("Исходный список:");
    Console.WriteLine(string.Join(" ", students));
    Array.Sort(students);
    Console.WriteLine("Список по алфавиту:");
    Console.WriteLine(string.Join(" ", students));
    Console.WriteLine("Студенты с именем на букву А:");
    foreach (string student in students)
    {
      string[] parts = student.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
      if (parts[1][0] == 'А')
      {
        Console.WriteLine(student);
      }
    }
    Console.WriteLine($"Общая длина всех строк: {total}");


    Console.WriteLine("\n\nЗадание 14");
    Console.Write("Введите слова через пробел: ");
    string text14 = Console.ReadLine();
    string[] words14 = text14.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

    string[] keys = new string[words14.Length];
    for (int i = 0; i < words14.Length; i++)
    {
      char[] chars = new char[words14[i].Length];
      for (int j = 0; j < chars.Length; j++)
      {
        chars[j] = words14[i][j];
      }
      Array.Sort(chars);
      keys[i] = new string(chars);
    }
    int pairs = 0;
    for (int i = 0; i < words14.Length; i++)
    {
      for (int j = i + 1; j < words14.Length; j++)
      {
        if (keys[i] == keys[j] && words14[i] != words14[j])
        {
          Console.WriteLine($"{words14[i]} и {words14[j]}");
          pairs++;
        }
      }
    }
    Console.WriteLine($"Количество пар анаграмм: {pairs}");


    Console.WriteLine("\n\nЗадание 15");
    Console.Write("Введите текст для заданий 15 и 16 через пробел: ");
    string text15 = Console.ReadLine();
    string[] items = text15.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
    foreach (string word in items)
    {
      bool palindrome = true;
      for (int i = 0; i < word.Length / 2; i++)
      {
        if (word[i] != word[word.Length - 1 - i])
        {
          palindrome = false;
          break;
        }
      }
      if (palindrome && word != items[items.Length - 1])
      {
        Console.WriteLine(word);
      }
    }


    Console.WriteLine("\n\nЗадание 16");
    for (int i = 0; i < items[0].Length; i++)
    {
      bool same = true;
      foreach (string word in items)
      {
        if (i >= word.Length || word[i] != items[0][i])
        {
          same = false;
          break;
        }
      }
      if (same)
      {
        Console.Write(items[0][i]);
      }
    }
    Console.WriteLine();


    Console.WriteLine("\n\nЗадание 17");
    Console.Write("Введите строку из заглавных латинских букв: ");
    string text17 = Console.ReadLine();
    string result17 = "";
    int count17 = 0;
    for (int i = 0; i < text17.Length; i++)
    {
      count17++;
      if (i == text17.Length - 1 || text17[i] != text17[i + 1])
      {
        result17 += text17[i];
        result17 += count17;
        count17 = 0;
      }
    }
    Console.WriteLine($"Сжатая строка: {result17}");
  }
}
