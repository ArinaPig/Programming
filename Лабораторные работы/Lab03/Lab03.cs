//Лабораторная работа 25.09.2026 ФИТ-261 Ивлева Арина и Карпова Алиса

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

class Lab3 
{
  static void Main()
  {
    //Задание 1

    {
      decimal cost1;

      Console.Write("Введите цену 1 кг конфет: ");
      cost1 = Convert.ToDecimal(Console.ReadLine());

      for (int i = 1; i <= 10; i++)
      {
        Console.WriteLine($"Цена {i} кг конфет: {cost1 * i}");
      }
    }


    //Задание 2
    {
      long sum = 0;

      Console.Write("Введите первое число диапазона: ");
      int a2 = Convert.ToInt32(Console.ReadLine());

      Console.Write("Введите второе число диапазона: ");
      int b2 = Convert.ToInt32(Console.ReadLine());

      if (a2 <= b2)
      {
        for (long i = a2; i <= b2; i++)
        {
          sum += i;
        }

        Console.WriteLine($"Среднее арифметическое: {(double)sum / ((long)b2 - a2 + 1)}");
      }
      else
      {
        Console.WriteLine("Начало диапазона должно быть не больше конца.");
      }
    }


    //Задание 3

    {
      decimal cost, sum3 = 0M;

      for (int i = 1; i <= 20; i++)
      {
        Console.Write($"Введите стоимость {i} товара: ");
        cost = Convert.ToDecimal(Console.ReadLine());
        sum3 += cost;
      }

      Console.WriteLine($"Среднее арифметическое: {sum3 / 20}");
    }


    //Задание 4
    {
      int count = 2;

      for (int i = 3; i <= 24; i+=3)
      {
        Console.WriteLine($"Через {i} часов будет {count} амёб");
        count *= 2;
      }
    }


    //Задание 5

    {
      double sum = 10, run = 10;

      for (int i = 2; i <= 10; i++)
      {
        run *= 1.1;
        Console.WriteLine($"Пробег лыжника за {i} день: {run}");
        if (i <= 7)
        {
          sum += run;
        }
      }

      Console.WriteLine($"За первые 7 дней тренировок лыжник пробежал {sum} км");
    }


    //Задание 6
    {
      long sum6 = 0;
      int count6 = 0, a6;

      Console.Write("Введите количество чисел в последовательности: ");
      int n = Convert.ToInt32(Console.ReadLine());

      for (int i = 1; i <= n; i++)
      {
        Console.Write($"Введите {i} число: ");
        a6 = Convert.ToInt32(Console.ReadLine());
        sum6 += a6;

        if (a6 > 0)
        {
          count6++;
        }
      }

      Console.WriteLine($"Сумма всех чисел последовательности: {sum6}");
      Console.WriteLine($"Количество положительных чисел в последовательности: {count6}");
    }


    //Задание 7
    {
      decimal x = 0M;

      for (decimal i = 1M; i <= 10; i++)
      {
        x += 1/i;
        Console.WriteLine(x);
      }

      Console.WriteLine($"X = {x}");
    }


    //Задание 8
    {
      long z = 1;

      for (int i = 2; i <= 20; i+=2)
      {
        z *= i;
      }

      Console.WriteLine($"Z = {z}");
    }


    //Задание 9

    {
      double x, Y = 0;

      Console.Write("Введите значение x: ");
      x = Convert.ToDouble(Console.ReadLine());

      for (int i = 1; i <= 9; i++)
      {
        if (i % 2 != 0)
        {
          Y -= i * i * x;
        } 
        else if (i % 2 == 0)
        {
          Y += i * i * x;
        }
      }
    
      Console.WriteLine($"Y = {Y}");
    }


    // Задание 10
    {
      Console.Write("Введите число х: ");
      decimal y = 0, x = Convert.ToDecimal(Console.ReadLine());

      for (int i = 1; i<18; i+=2)
      {
        y += x/i;
      }

      Console.WriteLine($"Y = {y}");
    }


    //Задание 11
    {
      long y =1, n;
      Console.Write("Введите число n: ");
      n = Convert.ToInt64(Console.ReadLine());
      for (int i = 1; i <= n; i++)
      {
        y *= i;
      }
      Console.WriteLine($"Y = n! = {y}");
    }


    //Задание 12

    {
      double Y = 1;

      for (int i = 1; i <= 10; i++)
      {
        if (i % 2 != 0)
        {
          Y -= Math.Pow(3, i);
        }
        else if (i % 2 == 0)
        {
          Y += Math.Pow(3, i);
        }
      }
    
      Console.WriteLine($"Y = {Y}");
    }


    //Задание 13
    {
      int count = 0;
      double a13=1000, b13=1000, c13=1000;

      Console.Write("Введите сколько будет чисел ");
      int n = Convert.ToInt32(Console.ReadLine());
      for (int i = 1; i <= n; i++)
      {
        Console.Write($"Введите {i} число: ");
        c13 = Convert.ToDouble(Console.ReadLine());
        if (i>= 3 && (a13 < b13) && (c13<b13))
        {
          count++;
        }

        a13 = b13;
        b13 = c13;
      }

      Console.WriteLine($"{count} чисел больше своих соседей");
    }


    //Задание 14
    
    {
      int count14 = 0;
      int cur = 0, prev = 0;

      Console.Write("Введите сколько будет чисел: ");
      int n = Convert.ToInt32(Console.ReadLine());

      for (int i = 1; i <= n; i++)
      {
        prev = cur;
        Console.Write($"Введите {i} ненулевое целое число: ");
        if (!int.TryParse(Console.ReadLine(), out cur) || cur == 0)
        {
          Console.WriteLine("Нужно ввести ненулевое целое число.");
          return;
        }

        if ((cur > 0 && prev < 0) || (cur < 0 && prev > 0))
        {
          count14++;
        }
      }
      Console.WriteLine($"Знак меняется {count14} раз");
    }


    // Задание 15
    {
      Console.Write("Введите натуральное число: ");
      if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
      {
        long sum = 0;
        for (int i = 1; i <= n / 2; i++)
        {
          if (n % i == 0)
          {
            sum += i;
          }
        }

        if (sum == n)
        {
          Console.WriteLine("Число совершенное");
        }
        else
        {
          Console.WriteLine("Число несовершенное");
        }
      }
      else
      {
        Console.WriteLine("Нужно ввести натуральное число больше нуля.");
      }
    }





  }
}
