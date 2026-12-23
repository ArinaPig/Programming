//Лабораторная работа 11.09.2026 ФИТ-261 Ивлева Арина и Карпова Алиса

using System;
using System.Runtime.CompilerServices;

class Lab1_1
{
  static void Main()
  {
    Console.WriteLine("Задание 1");
    int k, h, m, s;

    Console.Write("Введите k: ");
    k = Convert.ToInt32(Console.ReadLine());

    h = k / 3600;
    k %= 3600;
    m = k / 60;
    k %= 60;
    s = k;

    Console.WriteLine($"С начала суток прошло {h} часов {m} минут {s} секунд.");


    Console.WriteLine("Задание 2");
    double a2, b2, h2;

    Console.Write("Введите a: ");
    a2 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите b: ");
    b2 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите h: ");
    h2 = Convert.ToDouble(Console.ReadLine());

    double S2 = (a2+b2) / 2 * h2;
    Console.WriteLine(Math.Sqrt(a2*b2));

    double V2 = h2 * (a2 + Math.Sqrt(a2*b2) + b2) / 3;

    Console.WriteLine($"Площадь трапеции: {S2} \nОбъем усеченного конуса: {V2}.");


    Console.WriteLine("Задание 3");
    double R3, S3, V3, relation;

    Console.Write("Введите R: ");
    R3 = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine(Math.Pow(2,3));

    V3 = (4 * Math.PI * Math.Pow(R3, 3)) / 3;

    S3 = Math.PI * Math.Pow(R3,2);

    relation = V3 / S3;

    Console.WriteLine($"{V3} {S3} {relation}");


    Console.WriteLine("Задание 4");
    double a4, b4, c4, ma, mb, mc;

    Console.Write("Введите сторону a: ");
    a4 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите сторону b: ");
    b4 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите сторону c: ");
    c4 = Convert.ToDouble(Console.ReadLine());

    ma = (Math.Sqrt(2* Math.Pow(c4,2) + 2* Math.Pow(b4,2) - Math.Pow(a4,2))) / 2;
    mb = (Math.Sqrt(2* Math.Pow(c4,2) + 2* Math.Pow(a4,2) - Math.Pow(b4,2))) / 2;
    mc = (Math.Sqrt(2* Math.Pow(a4,2) + 2* Math.Pow(b4,2) - Math.Pow(c4,2))) / 2;

    Console.WriteLine($"{ma} {mb} {mc}");
    
 
    Console.WriteLine("Задание 5");
    double R5, h5, S5, V5;

    Console.Write("Введите h: ");
    h5 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите R: ");
    R5 = Convert.ToDouble(Console.ReadLine());

    S5 = Math.PI * R5 * Math.Sqrt(Math.Pow(R5, 2) + Math.Pow(h5, 2)) + Math.PI * Math.Pow(R5, 2);

    V5 = Math.PI * Math.Pow(R5, 2) * h5 / 3;

    Console.WriteLine(Math.Pow(R5, 2) + Math.Pow(h5, 2));
    Console.WriteLine($"Площадь полной поверхности конуса: {S5} Объем конуса: {V5}");


    Console.WriteLine("Задание 6");
    double R6, V6, S6;

    Console.Write("Введите радиус: ");
    R6 = Convert.ToDouble(Console.ReadLine());
    
    V6 = 4 * Math.PI * Math.Pow(R6,3) / 3;
    S6 = 4 * Math.PI * Math.Pow(R6,2);

    Console.WriteLine($"Объем шара: {Math.Round(V6, 3)}, Площадь поверхности шара: {Math.Round(S6,3)}");


    Console.WriteLine("Задание 7");
    double x1, y1, x2, y2, dist;

    Console.Write("Введите x1: ");
    x1 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите y1: ");
    y1 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите x2: ");
    x2 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите y2: ");
    y2 = Convert.ToDouble(Console.ReadLine());

    dist = Math.Sqrt(Math.Pow(x1-x2,2) + Math.Pow(y1-y2, 2));

    Console.WriteLine(dist);


    Console.WriteLine("Задание 8");
    double a8, b8, res;

    Console.Write("Введите a: ");
    a8 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите b: ");
    b8 = Convert.ToDouble(Console.ReadLine());

    res = (Math.Abs(a8-b8)+(a8+b8)) / 2;

    Console.WriteLine($"Максимальное значение: {res}");


    Console.WriteLine("Задание 9");
    double a9, b9;

    Console.Write("Введите a: ");
    a9 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите b: ");
    b9 = Convert.ToDouble(Console.ReadLine());

    a9 += b9;
    b9 = a9-b9;
    a9 -= b9;

    Console.WriteLine($"a = {a9}, b = {b9}");


    Console.WriteLine("Задание 10");
    double a10, b10, c10, mid;

    Console.Write("Введите а: ");
    a10 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите b: ");
    b10 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите c: ");
    c10 = Convert.ToDouble(Console.ReadLine());

    mid = (a10+b10+c10) / 3;
    Console.WriteLine($"Среднее арифметическое: {mid}");


    Console.WriteLine("Задание 11");
    double c11_1, c11_2, c11_3, sum11;

    Console.Write("Введите цену 1-го товара: ");
    c11_1 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите цену 2-го товара: ");
    c11_2 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите цену 3-го товара: ");
    c11_3 = Convert.ToDouble(Console.ReadLine());

    sum11 = 0.13 * (c11_1 + c11_2 + c11_3);

    Console.WriteLine($"Скидка составляет: {Math.Round(sum11, 1)}");


    Console.WriteLine("Задание 12");
    int n, sum12;

    Console.Write("Введите трехзначное число: ");
    n = Convert.ToInt32(Console.ReadLine());

    sum12 = n/100 + n % 100 /10 + n % 10;

    Console.WriteLine($"Сумма цифр: {sum12}");


    Console.WriteLine("Задание 13");
    double a13, b13, c13;

    Console.Write("Введите значение 1-го катета: ");
    a13 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите значение 2-го катета: ");
    b13 = Convert.ToDouble(Console.ReadLine());

    c13 = Math.Sqrt(Math.Pow(a13, 2) + Math.Pow(b13, 2));

    Console.Write($"Значение гипотенузы: {Math.Round(c13, 5)}");
  }
}
