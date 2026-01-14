using System;
using System.Numerics;

namespace SimpleMathLib
{
    
    public static class FactorialHelper
    {
        private const int limit = 20;

        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Число не может быть отрицательным");
            }

            if (n > limit)
            {
                throw new OverflowException($"Число не должно превышать {limit}");
            }

            long result = 1;

            for (int i = 2; i <= n; i++) 
            { 
                result *= i; 
            }
            return result;
        }

        public static BigInteger FactorialBig(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Число не может быть отрицательным");
            }

            var factorial = new BigInteger(1);

            for (int i = 2; i <= n; i++)
            {
                factorial *= i;
            }

            return factorial;
        }
    }

   
    public static class SeriesCalculator
    {
        public static double SumOfArithmeticProgression(double firstNum, double difference, int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Не может быть отрицательным");
            }


            if (n == 0) return 0;
            
            return (n / 2.0) * (2 * firstNum + (n - 1) * difference);
        }

        public static double SumOfGeometricProgression(double firstNum, double ratio, int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Не может быть отрицательным");
            }

            if (n == 0) return 0;

            if (Math.Abs(ratio - 1.0) < 0.000001) return firstNum * n;

            return firstNum * (1 - Math.Pow(ratio, n)) / (1 - ratio);
        }

        public static double SumOfSeries(Func<int, double> termFormula, int n)
        {
            if (termFormula == null)
            {
                throw new ArgumentNullException(nameof(termFormula));
            }

            if (n < 0)
            {
                throw new ArgumentException("Количество членов не может быть отрицательным");
            }

            double sum = 0;
            for (int i = 1; i <= n; i++) sum += termFormula(i);
            return sum;
        }
    }

    // Пасхалка для Марка
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Математические функции");

            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 - Факториал (до 20)");
                Console.WriteLine("2 - Факториал (BigInteger)");
                Console.WriteLine("3 - Арифметическая прогрессия");
                Console.WriteLine("4 - Геометрическая прогрессия");
                Console.WriteLine("5 - Сумма ряда");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        RunFactorial();
                        break;
                    case "2":
                        RunFactorialBig();
                        break;
                    case "3":
                        RunArithmeticProgression();
                        break;
                    case "4":
                        RunGeometricProgression();
                        break;
                    case "5":
                        RunSeries();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Некорректный ввод");
                        break;
                }
            }
        }

        static void RunFactorial()
        {
            Console.Write("Введите число n (0-20): ");
            if (!int.TryParse(Console.ReadLine(), out int n))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            try
            {
                long result = FactorialHelper.Factorial(n);
                Console.WriteLine($"Факториал {n} = {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void RunFactorialBig()
        {
            Console.Write("Введите число n: ");
            if (!int.TryParse(Console.ReadLine(), out int n))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            try
            {
                BigInteger result = FactorialHelper.FactorialBig(n);
                Console.WriteLine($"Факториал {n} = {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void RunArithmeticProgression()
        {
            Console.Write("Первый член (a): ");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            Console.Write("Разность (d): ");
            if (!double.TryParse(Console.ReadLine(), out double d))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            Console.Write("Количество членов (n): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            try
            {
                double result = SeriesCalculator.SumOfArithmeticProgression(a, d, n);
                Console.WriteLine($"Сумма {n} членов: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void RunGeometricProgression()
        {
            Console.Write("Первый член (a): ");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            Console.Write("Знаменатель (r): ");
            if (!double.TryParse(Console.ReadLine(), out double r))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            Console.Write("Количество членов (n): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            try
            {
                double result = SeriesCalculator.SumOfGeometricProgression(a, r, n);
                Console.WriteLine($"Сумма {n} членов: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void RunSeries()
        {
            Console.WriteLine("Тип ряда:");
            Console.WriteLine("1 - Сумма натуральных чисел");
            Console.WriteLine("2 - Сумма квадратов");
            Console.WriteLine("3 - Гармонический ряд");
            Console.Write("Выбор: ");

            string type = Console.ReadLine();
            Func<int, double> formula;

            switch (type)
            {
                case "1":
                    formula = i => i;
                    break;
                case "2":
                    formula = i => i * i;
                    break;
                case "3":
                    formula = i => 1.0 / i;
                    break;
                default:
                    Console.WriteLine("Некорректный выбор");
                    return;
            }

            Console.Write("Количество членов (n): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            try
            {
                double result = SeriesCalculator.SumOfSeries(formula, n);
                Console.WriteLine($"Сумма {n} членов: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}