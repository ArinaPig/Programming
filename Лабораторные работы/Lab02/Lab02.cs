//Лабораторная работа 22.09.2026 ФИТ-261 Ивлева Арина и Карпова Алиса

using System;
using System.Diagnostics.CodeAnalysis;

class Lab2 
{
  static void Main()
  {
    //Задание 1

    Console.Write("Введите 1-е число: ");
    int a1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите 2-е число: ");
    int b1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите 3-е число: ");
    int c1 = Convert.ToInt32(Console.ReadLine());

    if (1 <= a1 && a1 <= 3)
    {
      Console.WriteLine(a1);
    }
    if (1 <= b1 && b1 <= 3)
    {
      Console.WriteLine(b1);
    }
    if (1 <= c1 && c1 <= 3)
    {
      Console.WriteLine(c1);
    }


    //Задание 2

    Console.Write("Введите 1-е число: ");
    int a2 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите 2-е число: ");
    int b2 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите 3-е число: ");
    int c2 = Convert.ToInt32(Console.ReadLine());

    if (b2 <= a2 && b2 <= c2)
    {
      Console.WriteLine(b2);
    }
    else if (c2 <= a2 && c2 <= b2)
    {
      Console.WriteLine(c2);
    }
    else
    {
      Console.WriteLine(a2);
    }


    //Задание 3

    Console.WriteLine("Введите год: ");
    int year = Convert.ToInt32(Console.ReadLine());

    if (year % 4 == 0)
    {
      if (year % 100 != 0 || year % 400 == 0)
      {
        Console.WriteLine($"{year} - високосный"); 
      }
      else
      {
        Console.WriteLine($"{year} - невисокосный");
      }
    }
    else if (year % 4 != 0)
    {
      Console.WriteLine($"{year} - невисокосный");
    }


    //Задание 4

    Console.Write("Введите сумму покупки: ");
    int price = Convert.ToInt32(Console.ReadLine());

    if (price <= 500)
    {
      Console.WriteLine($"Скидки нет: {price}");
    }
    else if (price <= 1000)
    {
      Console.WriteLine($"Цена со скидкой: {price * 0.97}"); 
    }
    else
    {
      Console.WriteLine($"Цена со скидкой: {price * 0.95}");
    }


    //Задание 5

    Console.Write("Введите номер месяца: ");
    int month = Convert.ToInt32(Console.ReadLine());

    switch (month)
      {
        case 1:
          Console.WriteLine("Январь");
          break;
        case 2:
          Console.WriteLine("Февраль");
          break;
        case 3:
          Console.WriteLine("Март");
          break;
        case 4:
          Console.WriteLine("Апрель");
          break;
        case 5:
          Console.WriteLine("Май");
          break;
        case 6:
          Console.WriteLine("Июнь");
          break;
        case 7:
          Console.WriteLine("Июль");
          break;
        case 8:
          Console.WriteLine("Август");
          break;
        case 9:
          Console.WriteLine("Сентябрь");
          break;
        case 10:
          Console.WriteLine("Октябрь");
          break;
        case 11:
          Console.WriteLine("Ноябрь");
          break;
        case 12:
          Console.WriteLine("Декабрь");
          break;
        default:
          Console.WriteLine("Ошибка!");
          break;
      };


    //Задание 6

    int count = 0;

    Console.Write("Введите 1-е число: ");
    int a6 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите 2-е число: ");
    int b6 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите 3-е число: ");
    int c6 = Convert.ToInt32(Console.ReadLine());

    if (a6 > 0)
    {
      count++;
    }
    if (b6 > 0)
    {
      count++;
    }
    if (c6 > 0)
    {
      count++;
    }

    Console.WriteLine($"Количество положительных чисел: {count}");


    //Задание 7

    Console.Write("Введите координату x: ");
    int x7 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите координату y: ");
    int y7 = Convert.ToInt32(Console.ReadLine());

    if (x7 == 0 && y7 == 0)
    {
      Console.WriteLine("Точка находится в начале координат.");
    }
    else if (x7 == 0 && y7 != 0)
    {
      Console.WriteLine("Точка находится на оси ординат.");
    }
    else if (x7 != 0 && y7 == 0)
    {
      Console.WriteLine("Точка находится на оси абсцисс.");
    }
    else if (x7 > 0 && y7 > 0)
    {
      Console.WriteLine("Точка находится в I четверти.");
    }
    else if (x7 < 0 && y7 > 0)
    {
      Console.WriteLine("Точка находится во II четверти.");
    }
    else if (x7 < 0 && y7 < 0)
    {
      Console.WriteLine("Точка находится в III четверти.");
    }
    else if (x7 > 0 && y7 < 0)
    {
      Console.WriteLine("Точка находится в IV четверти.");
    }


    //Задание 8

    Console.Write("Введите цифру: ");
    int numb8 = Convert.ToInt32(Console.ReadLine());

    switch (numb8)
    {
      case 0:
        Console.WriteLine("Ноль");
        break;
      case 1:
        Console.WriteLine("Один");
        break;
      case 2:
        Console.WriteLine("Два");
        break;
      case 3:
        Console.WriteLine("Три");
        break;
      case 4:
        Console.WriteLine("Четыре");
        break;
      case 5:
        Console.WriteLine("Пять");
        break;
      case 6:
        Console.WriteLine("Шесть");
        break;
      case 7:
        Console.WriteLine("Семь");
        break;
      case 8:
        Console.WriteLine("Восемь");
        break;
      case 9:
        Console.WriteLine("Девять");
        break;
      default:
        Console.WriteLine("Ошибка!");
        break;
    }


    //Задание 9

    Console.Write("Введите число от 1 до 30: ");
    int k = Convert.ToInt32(Console.ReadLine());

    if (k == 1 || k == 1 + 7 || k == 1 + 14 || k == 1 + 21 || k == 1 + 28)
    {
      Console.WriteLine("Сегодня понедельник.");
    }
    else if (k == 2 || k == 2 + 7 || k == 2 + 14 || k == 2 + 21 || k == 2 + 28)
    {
      Console.WriteLine("Сегодня вторник.");
    }
    else if (k == 3 || k == 3 + 7 || k == 3 + 14 || k == 3 + 21)
    {
      Console.WriteLine("Сегодня среда.");
    }
    else if (k == 4 || k == 4 + 7 || k == 4 + 14 || k == 4 + 21)
    {
      Console.WriteLine("Сегодня четверг.");
    }
    else if (k == 5 || k == 5 + 7 || k == 5 + 14 || k == 5 + 21)
    {
      Console.WriteLine("Сегодня пятница.");
    }
    else if (k == 6 || k == 6 + 7 || k == 6 + 14 || k == 6 + 21)
    {
      Console.WriteLine("Сегодня суббота.");
    }
    else if (k == 7 || k == 7 + 7 || k == 7 + 14 || k == 7 + 21)
    {
      Console.WriteLine("Сегодня воскресенье.");
    }
    else
    {
      Console.WriteLine("Ошибка!");
    }


    //Задание 10
    double r10, h10, S10, V10;

    Console.Write("Введите номер: ");
    int numb10 = Convert.ToInt32(Console.ReadLine());

    switch (numb10)
    {
      case 1:
        Console.WriteLine("Площадь круга");
        Console.Write("Введите радиус: ");
        r10 = Convert.ToInt32(Console.ReadLine());
        S10 = Math.PI * Math.Pow(r10, 2);
        Console.WriteLine($"Площадь круга {S10}");
        break;
      case 2:
        Console.WriteLine("Объем шара");
        Console.Write("Введите радиус: ");
        r10 = Convert.ToInt32(Console.ReadLine());
        V10 = Math.PI * Math.Pow(r10, 3) * 4 / 3;
        Console.WriteLine($"Объем шара {V10}");
        break;
      case 3:
        Console.WriteLine("Объем цилиндра");
        Console.Write("Введите радиус: ");
        r10 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите высоту: ");
        h10 = Convert.ToInt32(Console.ReadLine());
        V10 = Math.PI * Math.Pow(r10, 2) * h10;
        Console.WriteLine($"Объем цилиндра {V10}");
        break;
      case 4:
        Console.WriteLine("Площадь поверхности сферы");
        Console.Write("Введите радиус: ");
        r10 = Convert.ToInt32(Console.ReadLine());
        S10 = Math.PI * Math.Pow(r10, 2) * 4;
        Console.WriteLine($"Площадь поверхности сферы {S10}");
        break;
      default:
        Console.WriteLine("Ошибка!");
        break;
    }


    //Задание 11

    double a11, b11, h11, S11;

    Console.Write("Введите номер: ");
    int numb11 = Convert.ToInt32(Console.ReadLine());

    switch (numb11)
    {
      case 1:
        Console.WriteLine("Площадь прямоугольника");
        Console.WriteLine("Введите стороны прямоугольника: ");
        a11 = Convert.ToDouble(Console.ReadLine());
        b11 = Convert.ToDouble(Console.ReadLine());
        S11 = a11 * b11;
        Console.WriteLine($"Площадь прямоугольника {S11}");
        break;
      case 2:
        Console.WriteLine("Площадь параллелограмма");
        Console.WriteLine("Введите основание параллелограмма: ");
        a11 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите высоту параллелограмма: ");
        h11 = Convert.ToDouble(Console.ReadLine());
        S11 = a11 * h11;
        Console.WriteLine($"Площадь параллелограмма {S11}");
        break;
      case 3:
        Console.WriteLine("Площадь трапеции");
        Console.WriteLine("Введите основания трапеции: ");
        a11 = Convert.ToDouble(Console.ReadLine());
        b11 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите высоту трапеции: ");
        h11 = Convert.ToDouble(Console.ReadLine());
        S11 = (a11 + b11) / 2 * h11;
        Console.WriteLine($"Площадь трапеции {S11}");
        break;
      default:
        Console.WriteLine("Ошибка!");
        break;
    }


    //Задание 12

    Console.WriteLine("Введите целое число: ");
    int Z = Convert.ToInt32(Console.ReadLine());

    int remainder = Z % 5;
    if (remainder < 0)
    {
      remainder = remainder + 5;
    }

    switch (remainder)
    {
      case 0:
        Console.WriteLine("Остаток ноль");
        break;
      case 1:
        Console.WriteLine("Остаток один");
        break;
      case 2:
        Console.WriteLine("Остаток два");
        break;
      case 3:
        Console.WriteLine("Остаток три");
        break;
      case 4:
        Console.WriteLine("Остаток четыре");
        break;
      default:
        Console.WriteLine("Ошибка!");
        break; 
    }


    //Задание 13
    double expr1, expr2, func1;

    expr1 = 2 * Math.Pow((10 + Math.Pow(10, 0.1)), 0.1) + 2 * Math.Pow(10, -3);
    expr2 = Math.PI / 12 + Math.Asin(Math.Sqrt(3)/2);

    Console.WriteLine($"expr1 {expr1}");
    Console.WriteLine($"expr2 {expr2}");


    if (1/expr1 > expr2)
    {
      func1 = Math.Acos((expr1-expr2)/(1+expr1 * Math.Sin(expr2)));
      Console.WriteLine($"func {func1}");
    }
    else if (1/expr1 <= expr2)
    {
      func1 = Math.Sin(expr2)/(expr1 * Math.Sqrt(expr1)) + Math.Exp(Math.Pow(expr1, 2)-1);
      Console.WriteLine($"func {func1}");
    }


    //Задание 14
    double p, q, u14, f;

    p = Math.Exp(Math.Pow(Math.Sin(2.0/3.0), 3.0)) + Math.Log(Math.Atan(2.0/3.0));
    q = 7.5 * Math.Pow(Math.Cbrt(2.8), -8) - Math.Log10(Math.Pow(1.6, Math.Cbrt(1.2)));

    Console.WriteLine($"p = {p}, q = {q}");

    if (p * p > q)
    {
      u14 = Math.Pow(p * p - q,0.2);
      f = Math.Sin(p * p);
      Console.WriteLine($"u = {u14}, f = {f}");
    }
    else if (p * p <= q)
    {
      u14 = 2 * Math.Asin(p * p / q);
      f = Math.Sin(q);
      Console.WriteLine($"u = {u14}, f = {f}");
    }


    //Задание 15

    double x, y, z, u15, v15, t;

    Console.Write("Введите значение x: ");
    x = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите значение y: ");
    y = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите значение z: ");
    z = Convert.ToDouble(Console.ReadLine());

    u15 = Math.Cos(Math.Abs(x + Math.Cbrt(Math.Abs(y)))) + Math.Sin(z - (Math.Pow(x, 10)/(1 + y * y + z * z)));
    v15 = Math.Exp(-x * x) + Math.Pow(Math.Abs(x + y + z), 1.0/7) + Math.Exp(y);

    Console.WriteLine($"u = {u15}, v = {v15}");

    if (Math.Pow(u15, 2) + Math.Pow(v15, 2) >= 5)
    {
      t = Math.Log2(v15) + u15 * u15 + Math.Pow(5, 1.0/5);
      Console.WriteLine($"t = {t}");
    }
    else if (Math.Pow(u15, 2) + Math.Pow(v15, 2) < 5)
    {
      t = Math.Log(v15) + Math.Pow(u15*u15, 1.0/3) + Math.Sin(Math.Sqrt(5));
      Console.WriteLine($"t = {t}");
    }


    // //Задание 16
    double x16, y16, f16, u16;

    Console.Write("Введите значение x: ");
    x16 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите значение y: ");
    y16 = Convert.ToDouble(Console.ReadLine());

    if (Math.Abs(x16) >= Math.Abs(y16))
    {
      f16 = Math.Log(Math.Abs(x16+y16))/(Math.Log(Math.Abs(x16))+Math.Log(Math.Abs(y16))) - Math.Sin(Math.Pow(Math.Pow(x16, 8.0) + Math.Pow(y16, 4.0), 1.0/5));
      Console.WriteLine($"f = {f16}");
    }
    else if (Math.Abs(x16) < Math.Abs(y16))
    {
      f16 = Math.Asin((Math.Abs(x16))/(Math.Sqrt(x16*x16 + y16*y16))) + Math.Exp(Math.Cos(Math.Sqrt(Math.Abs(x16+y16))));
      Console.WriteLine($"f = {f16}");
    }

    if (Math.Pow(x16, 8.0) + Math.Pow(y16, 8.0) >= 12)
    {
      u16 = Math.Sin(Math.Abs(x16 - (y16/(Math.Pow(x16, 8.0) + Math.Pow(y16, 8.0)))));
      Console.WriteLine($"u = {u16}");
    }
    else if (Math.Pow(x16, 8.0) + Math.Pow(y16, 8.0) < 12)
    {
      u16 = Math.Cos(Math.Abs(x16 - (y16/(Math.Pow(x16, 8.0) + Math.Pow(y16, 8.0)))));
      Console.WriteLine($"u = {u16}");
    }




    

  }
}
