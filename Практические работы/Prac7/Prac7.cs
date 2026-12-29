//Практическая работа 7. Отгадай число

using System;

class Prac7
{
  static void Main()
  {
    int n = Convert.ToInt32(Console.ReadLine());
    const long limit = 2000000000;
    long left = -2 * limit;
    long right = 2 * limit;

    long value = left;
    long a = 1;

    for (int i = 0; i < n; i++)
    {
      var line = Console.ReadLine();
      if (line == null)
        return;

      string[] data = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

      if (data[0] == "*")
      {
        int factor = Convert.ToInt32(data[1]);
        value *= factor;
        a *= factor;
      }
      else
      {
        int sign = 1;
        if (data[0] == "-")
          sign = -1;

        if (data[1] == "x")
        {
          value += sign * left;
          a += sign;
        }
        else
          value += sign * Convert.ToInt32(data[1]);
      }

      if (a != 0)
      {
        long step = a;
        long start = value;
        if (step < 0)
        {
          step = -step;
          start = -start;
        }

        long last = (limit - start) / step;
        if (last < right - left)
          right = left + last;

        if (start < -limit)
        {
          long first = (-limit - start + step - 1) / step;
          left += first;
          value += a * first;
        }
      }

      if (left == right)
        a = 0;
    }

    int result = Convert.ToInt32(Console.ReadLine());
    long x = left;
    if (a != 0)
      x += (result - value) / a;

    Console.WriteLine(x);
  }
}
