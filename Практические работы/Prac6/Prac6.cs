//Практическая работа 6. Зельеварение

using System;
using System.Text;

class Prac6
{
  static void Main()
  {
    string[] spells = new string[100];
    int step = 0;
    string? line = Console.ReadLine();
    while (!string.IsNullOrEmpty(line))
    {
      string[] words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
      StringBuilder ingredients = new StringBuilder();
      for (int i = 1; i < words.Length; i++)
      {
        if (int.TryParse(words[i], out int number))
        {
          ingredients.Append(spells[number - 1]);
        }
        else
        {
          ingredients.Append(words[i]);
        }
      }

      switch (words[0])
      {
        case "DUST":
          spells[step] = $"DT{ingredients}TD";
          break;
        case "MIX":
          spells[step] = $"MX{ingredients}XM";
          break;
        case "WATER":
          spells[step] = $"WT{ingredients}TW";
          break;
        case "FIRE":
          spells[step] = $"FR{ingredients}RF";
          break;
      }

      step++;
      line = Console.ReadLine();
    }

    Console.WriteLine(spells[step - 1]);
  }
}
