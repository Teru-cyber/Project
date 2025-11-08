using Lesson11;
using System;
using System.Threading.Tasks;
using System.Threading;


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Viberi variant");
        Console.WriteLine("1.трапеция");
        Console.WriteLine("2.квадрат");
        Console.WriteLine("3.ромб");
        Console.WriteLine("i vvedi chislo varianta");
        ConsoleKeyInfo keyInfo = Console.ReadKey();
        
        try
        {
            int input = int.Parse(keyInfo.KeyChar.ToString());
            switch (input)
            {
                case 1:
                    Console.Write("\nВведите первую сторону: ");
                    int a = int.Parse(Console.ReadLine());
                    Console.Write("Введите вторую сторону: ");
                    int b = int.Parse(Console.ReadLine());
                    Console.Write("Введите третью сторону: ");
                    int c = int.Parse(Console.ReadLine());
                    Trapezoid trapezoid = new Trapezoid(a, b, c);
                    Console.WriteLine(trapezoid.GetInfo());
                    Console.WriteLine($"Площадь трапеции равна: {trapezoid.AreaSq()}");
                    break;
                case 2:
                    Console.Write("\nВведите первую сторону: ");
                    int d = int.Parse(Console.ReadLine());
                    Console.Write("Введите вторую сторону: ");
                    int e = int.Parse(Console.ReadLine());
                    Circle circle = new Circle(d);
                    Console.WriteLine(circle.GetInfo());
                    Console.WriteLine($"Площадь круга равна: {circle.AreaCircle()}");
                    break;
                case 3:
                    Console.Write("\nВведите первую сторону: ");
                    int f = int.Parse(Console.ReadLine());
                    Console.Write("Введите вторую сторону: ");
                    int g = int.Parse(Console.ReadLine());
                    Rhombus rhombus = new Rhombus(f, g);
                    Console.WriteLine(rhombus.GetInfo());
                    Console.WriteLine($"Площадь ромба равна: {rhombus.AreaRhombus()}");
                    break;


                default:
                    Console.WriteLine("Неизвестный вариант");
                    break;
            }
        }
        catch (FormatException) 
        {
            Console.WriteLine();
            Console.WriteLine("Произошла ошибка:ты написал букву вместо цифры ");
            Thread.Sleep(500);
        }
        
    }
}
