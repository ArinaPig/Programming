//Лабораторная работа 4 ФИТ-261 Ивлева Арина и Карпова Алиса

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

class Lab4 
{
  static void Main()
  {
    //Задание 1
    long S = 0;
    int positive = 0;

    Console.Write("Введите целые числа (0 для завершения): ");
    int n = Convert.ToInt32(Console.ReadLine());

    while (n != 0)
    {
      int nAbs = Math.Abs(n);
      int digitSum = 0;

      while (nAbs > 0)
      {
        digitSum += nAbs % 10;
        nAbs /= 10;
      }

      bool isPrime = digitSum >= 2;
      for (int i = 2; i * i <= digitSum; i++)
      {
        if (digitSum % i == 0)
          isPrime = false;
      }

      if (isPrime)
        S += n;


      if (n > 0)
      {
        int a = n;
        while (a > 0)
        {
          if (a % 10 == 2)
          {
            positive++;
            break;
          }

          a /= 10;
        }
      }

      n = Convert.ToInt32(Console.ReadLine());
    }

    Console.WriteLine($"а) Сумма чисел с простой суммой цифр: {S}");
    Console.WriteLine($"б) Количество положительных чисел, содержащих цифру 2: {positive}");


    //Задание 2
    int product2 = 1, n2, a2;

    Console.Write("Введите натуральное число: ");
    n2 = Convert.ToInt32(Console.ReadLine());

    while (n2 > 0)
    {
      a2 = n2 % 10;
      product2 *= a2;

      n2 /= 10;
    }

    Console.WriteLine($"Произведение цифр числа: {product2}");


    //Задание 3
    int position = 0, largestPosition = 0;
    long max_n = 0;

    Console.Write("Введите целые числа (0 для завершения): ");
    long n3 = Convert.ToInt32(Console.ReadLine());

    while (n3 != 0)
    {
      position++;

      if (n3 < 0)
      {
        long abs_n3 = Math.Abs(n3);
        int count = 0;

        while (abs_n3 > 0)
        {
          long digit = abs_n3 % 10;
          if (digit % 2 != 0)
            count++;

          abs_n3 /= 10;
        }

        if (count % 2 == 0 && (largestPosition == 0 || n3 > max_n))
        {
          max_n = n3;
          largestPosition = position;
        }
      }

      n3 = Convert.ToInt32(Console.ReadLine());
    }

    if (largestPosition != 0)
      Console.WriteLine($"Порядковый номер: {largestPosition}, наибольшее число: {max_n}");
    else
      Console.WriteLine("В последовательности нет подходящих отрицательных чисел.");


    //Задание 4
    int count4 = 0;

    Console.Write("Введите неотрицательные вещественные числа (отрицательное число для завершения): ");
    double previous = Convert.ToDouble(Console.ReadLine());

    if (previous >= 0)
    {
      double current = Convert.ToDouble(Console.ReadLine());

      while (current >= 0)
      {
        double next = Convert.ToDouble(Console.ReadLine());

        if (next < 0)
          break;

        if (current > previous && current > next)
          count4++;

        previous = current;
        current = next;
      }
    }

    Console.WriteLine($"Количество чисел, больших обоих соседей: {count4}");


    //Задание 5
    int count5 = 0;
    long sum5 = 0;

    Console.Write("Введите натуральное число: ");
    int n5 = Convert.ToInt32(Console.ReadLine());

    while (n5 > 0)
    {
      sum5 += n5 % 10;
      count5++;

      n5 /= 10;
    }

    Console.WriteLine($"Количество цифр в числе: {count5}, сумма цифр числа: {sum5}");


    //Задание 6
    double eps = 0.00001;

    Console.Write("Введите x для вычисления exp(x): ");
    double x = Convert.ToDouble(Console.ReadLine());
    double sum6 = double.NaN;

    if (!double.IsNaN(x))
    {
      double abs_x = Math.Min(Math.Abs(x), 1024);
      int squares = 0;

      while (abs_x > 1)
      {
        abs_x /= 2;
        squares++;
      }

      const long scale = 1L << 53;
      decimal x6 = (long)(abs_x * scale) / (decimal)scale;
      decimal sum = 1, term = 1;
      int number6 = 0;

      while (term != 0)
      {
        number6++;
        term = term * x6 / number6;
        sum += term;
      }

      while (squares > 0 && sum <= decimal.MaxValue / sum)
      {
        sum *= sum;
        squares--;
      }

      sum6 = Convert.ToDouble(sum.ToString());
      if (x < 0)
        sum6 = 1 / sum6;

      while (squares > 0)
      {
        sum6 *= sum6;
        squares--;
      }
    }

    double y2 = Math.Exp(x);
    double difference = Math.Abs(sum6 - y2);

    Console.WriteLine($"Сумма ряда: {sum6}");
    Console.WriteLine($"Значение Math.Exp(x): {y2}");
    Console.WriteLine($"Разница: {difference}");
    if (difference > eps)
      Console.WriteLine($"Разница превышает заданную точность {eps}.");


    //Задание 7
    Console.Write("Введите x для вычисления sin(x): ");
    double x7 = Convert.ToDouble(Console.ReadLine());
    x7 = Math.IEEERemainder(x7, 2 * Math.PI);

    double sum7 = x7, term7 = x7;
    int number7 = 1;

    do
    {
      term7 = -term7 * x7 * x7 / ((number7 + 1) * (number7 + 2));
      number7 += 2;

      if (Math.Abs(term7) >= eps)
        sum7 += term7;
    }
    while (Math.Abs(term7) >= eps);

    Console.WriteLine($"Сумма ряда для sin(x): {sum7}");


    //Задание 8
    double eps8 = 0.0001;

    Console.Write("Введите x для вычисления cos(x): ");
    double x8 = Convert.ToDouble(Console.ReadLine());
    double y8 = Math.Cos(x8);
    x8 = Math.IEEERemainder(x8, 2 * Math.PI);

    double sum8 = 1, term8 = 1;
    int number8 = 0;

    do
    {
      term8 = -term8 * x8 * x8 / ((number8 + 1) * (number8 + 2));
      number8 += 2;

      if (Math.Abs(term8) >= eps8)
        sum8 += term8;
    }
    while (Math.Abs(term8) >= eps8);

    Console.WriteLine($"Сумма ряда для cos(x): {sum8}");
    Console.WriteLine($"Значение Math.Cos(x): {y8}");
    Console.WriteLine($"Разница: {Math.Abs(sum8 - y8)}");


    //Задание 9
    int position9 = 0, largestPosition9 = 0, max_n9 = 0;

    Console.Write("Введите целые числа (0 для завершения): ");
    int n9 = Convert.ToInt32(Console.ReadLine());

    while (n9 != 0)
    {
      position9++;

      if (n9 < 0 && (largestPosition9 == 0 || n9 > max_n9))
      {
        max_n9 = n9;
        largestPosition9 = position9;
      }

      n9 = Convert.ToInt32(Console.ReadLine());
    }

    if (largestPosition9 != 0)
      Console.WriteLine($"Порядковый номер: {largestPosition9}, наибольшее отрицательное число: {max_n9}");
    else
      Console.WriteLine("В последовательности нет отрицательных чисел.");


    //Задание 10
    int count10 = 0;

    Console.Write("Введите ненулевые целые числа (0 для завершения): ");
    int previous10 = Convert.ToInt32(Console.ReadLine());

    if (previous10 != 0)
    {
      int current10 = Convert.ToInt32(Console.ReadLine());

      while (current10 != 0)
      {
        if ((previous10 < 0) != (current10 < 0))
          count10++;

        previous10 = current10;
        current10 = Convert.ToInt32(Console.ReadLine());
      }
    }

    Console.WriteLine($"Количество смен знака: {count10}");


    //Задание 11
    int previous11 = 1, current11 = 1, sum11 = previous11;

    while (current11 <= 1000)
    {
      sum11 += current11;

      int next11 = previous11 + current11;
      previous11 = current11;
      current11 = next11;
    }

    Console.WriteLine($"Сумма чисел Фибоначчи, не превосходящих 1000: {sum11}");


    //Задание 12
    Console.Write("Введите натуральное число: ");
    int n12 = Convert.ToInt32(Console.ReadLine());
    int a12 = n12;
    long reversed12 = 0;

    while (a12 > 0)
    {
      reversed12 = reversed12 * 10 + a12 % 10;
      a12 /= 10;
    }

    if (n12 == reversed12)
      Console.WriteLine("Число является палиндромом.");
    else
      Console.WriteLine("Число не является палиндромом.");
  }
}
