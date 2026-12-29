//Практическая работа 9. Обмен денег

using System;

class Prac9
{
  static void Main()
  {
    int[] source = ReadNumbers();
    int[] sourceUnlucky = ReadNumbers();
    int[] target = ReadNumbers();
    int[] targetUnlucky = ReadNumbers();
    int[] amount = ReadNumbers();
    if (source.Length == 0 || sourceUnlucky.Length == 0 || target.Length == 0
      || targetUnlucky.Length == 0 || amount.Length == 0)
      return;

    int total = 0;
    for (int i = 0; i < source[0]; i++)
    {
      int count = amount[i];
      for (int j = 1; j <= sourceUnlucky[0]; j++)
      {
        if (sourceUnlucky[j] <= amount[i])
          count--;
      }

      if (i > 0)
        total *= source[i];
      total += count;
    }

    int[] result = new int[target[0]];
    for (int i = target[0] - 1; i > 0; i--)
    {
      result[i] = total % target[i];
      total /= target[i];
    }
    result[0] = total;

    bool[] unlucky = new bool[1001];
    for (int i = 1; i <= targetUnlucky[0]; i++)
      unlucky[targetUnlucky[i]] = true;

    for (int i = 0; i < target[0]; i++)
    {
      int number = result[i];
      for (int j = 1; j <= number && j < unlucky.Length; j++)
      {
        if (unlucky[j])
          number++;
      }

      if (i > 0)
        Console.Write(" ");
      Console.Write(number);
    }
    Console.WriteLine();
  }

  static int[] ReadNumbers()
  {
    var line = Console.ReadLine();
    if (line == null)
      return new int[0];

    string[] data = line.Split(new char[] { ' ', '\u00a0' }, StringSplitOptions.RemoveEmptyEntries);
    int[] numbers = new int[data.Length];
    for (int i = 0; i < data.Length; i++)
      numbers[i] = Convert.ToInt32(data[i]);

    return numbers;
  }
}
