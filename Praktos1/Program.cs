using System;
using System.Globalization;

namespace Praktos1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Комплексное консольное приложение\n");

            Task1_Greeting();
            Console.WriteLine(new string('-', 50));

            Task2_Angle();
            Console.WriteLine(new string('-', 50));

            Task3_CircularRoad();
            Console.WriteLine(new string('-', 50));

            Task4_RandomNumber();
            Console.WriteLine(new string('-', 50));

            Task5_CalculateZ();
            Console.WriteLine(new string('-', 50));

            Task6_HeronArea();

            Console.WriteLine("\nРабота программы завершена. Нажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        static void Task1_Greeting()
        {
            Console.WriteLine("1. Знакомство");
            Console.Write("Как Вас зовут? ");
            string name = Console.ReadLine() ?? "Пользователь";

            Console.Write("Какой язык программирования Вы изучали ранее? ");
            string language = Console.ReadLine() ?? "неизвестный язык";

            Console.WriteLine($"\nЯ {name}, я уже знаю {language}!");
        }

        static void Task2_Angle()
        {
            Console.WriteLine("2. Угол наклона прямой");
            double x = ReadDouble("Введите координату X: ");
            double y = ReadDouble("Введите координату Y: ");

            if (x == 0)
            {
                Console.WriteLine("Прямая вертикальна, угол наклона: 90 градусов.");
                return;
            }

            double angleRad = Math.Atan(y / x);          
            double angleDeg = angleRad * 180.0 / Math.PI;

            Console.WriteLine($"Угол наклона прямой: {angleDeg:F2} градусов (или {angleRad:F4} радиан).");
        }

        static void Task3_CircularRoad()
        {
            Console.WriteLine("3. Движение по кольцевой дороге");
            const double RoadLength = 163.0;

            double v = ReadDouble("Введите скорость автомобиля (км/ч): ");
            double t = ReadDouble("Введите время в пути (ч): ");

            double totalDistance = v * t;
            double fullLaps = Math.Floor(totalDistance / RoadLength);
            double currentMark = totalDistance % RoadLength;

            if (Math.Abs(currentMark) < 0.00001)
                currentMark = 0;

            Console.WriteLine($"Через {t} ч автомобиль остановится на отметке {currentMark:F2} км.");
            Console.WriteLine($"Количество полных кругов: {fullLaps}.");
        }

        static void Task4_RandomNumber()
        {
            Console.WriteLine("4. Случайное число в диапазоне");
            int a = ReadInt("Введите первое целое число: ");
            int b = ReadInt("Введите второе целое число: ");

            int min = Math.Min(a, b);
            int max = Math.Max(a, b);

            Random random = new Random();
            int randomValue = random.Next(min, max + 1);

            Console.WriteLine($"Случайное число в диапазоне от {min} до {max}: {randomValue}");
        }

        static void Task5_CalculateZ()
        {
            Console.WriteLine("5. Вычисление значения Z");
            double a = ReadDouble("Введите число a: ");
            double b = ReadDouble("Введите число b: ");
            double c = ReadDouble("Введите число c: ");
            double d = ReadDouble("Введите число d: ");

            if (a == 0 || b == 0 || c == 0 || d == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль невозможно.");
                return;
            }
            if (d < 0)
            {
                Console.WriteLine("Ошибка: корень из отрицательного числа не определен.");
                return;
            }

            double part1 = (a / c) * (b / d);
            double part2 = (a * b - c) / (c * d);
            double part3 = Math.Sqrt(d);

            double z = part1 - part2 + part3;
            Console.WriteLine($"Результат вычисления Z: {z:F4}");
        }

        static void Task6_HeronArea()
        {
            Console.WriteLine("6. Площадь треугольника (формула Герона)");
            double side1 = ReadDouble("Введите длину первой стороны: ");
            double side2 = ReadDouble("Введите длину второй стороны: ");
            double side3 = ReadDouble("Введите длину третьей стороны: ");

            if (side1 <= 0 || side2 <= 0 || side3 <= 0 ||
                side1 + side2 <= side3 || side1 + side3 <= side2 || side2 + side3 <= side1)
            {
                Console.WriteLine("Ошибка: треугольник с такими сторонами не существует.");
                return;
            }

            double p = (side1 + side2 + side3) / 2.0;
            double area = Math.Sqrt(p * (p - side1) * (p - side2) * (p - side3));

            Console.WriteLine($"Площадь треугольника: {area:F2}");
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите число (разделитель - точка).");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число.");
            }
        }
    }
}