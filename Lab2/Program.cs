using System;

namespace Lab2
{
    public static class Mat
    {
        private const double PI = 3.14159265358979323846;
        private const double LN2 = 0.693147180559945309417;
        private const double eps = 1e-15;

        // модуль
        public static double abs(double x)
        {
            return x < 0 ? -x : x;
        }

        // синус через ряд Тейлора
        public static double sin(double x)
        {
            x = x % (2 * PI);

            if (x > PI) x -= 2 * PI;
            if (x < -PI) x += 2 * PI;

            double sum = x;
            double t = x;
            int n = 1;

            while (abs(t) > eps)
            {
                t *= -x * x / ((2 * n) * (2 * n + 1));
                sum += t;
                n++;

                if (n > 1000) break;
            }

            return sum;
        }

        // косинус через ряд Тейлора
        public static double cos(double x)
        {
            x = x % (2 * PI);

            if (x > PI) x -= 2 * PI;
            if (x < -PI) x += 2 * PI;

            double sum = 1;
            double t = 1;
            int n = 1;

            while (abs(t) > eps)
            {
                t *= -x * x / ((2 * n + 1) * (2 * n));
                sum += t;
                n++;

                if (n > 1000) break;
            }

            return sum;
        }

        // натуральный логарифм через ряд Тейлора
        public static double ln(double x)
        {
            if (x <= 0)
                throw new ArgumentException("Логарифм не определен");

            int k = 0;

            // приводим x к диапазону [0.5; 2]
            while (x > 2)
            {
                x /= 2;
                k++;
            }

            while (x < 0.5)
            {
                x *= 2;
                k--;
            }

            double y = (x - 1) / (x + 1);
            double y2 = y * y;
            double t = y;
            double sum = 0;
            int n = 1;

            while (abs(t) > eps)
            {
                sum += t / n;
                t *= y2;
                n += 2;

                if (n > 10000) break;
            }

            // ln(x исходного) = ln(x приведенного) + k * ln(2)
            return 2 * sum + k * LN2;
        }
    }

    public static class F
    {
        // главная функция по варианту
        public static double f(double x)
        {
            if (x >= 0)
            {
                if (x == 0)
                    throw new ArgumentException("Функция не определена при x = 0");

                double l = Mat.ln(x);
                double c = Mat.cos(x);

                return l * c;
            }
            else
            {
                double s = Mat.sin(x);
                double c = Mat.cos(x);
                double a = Mat.abs(s - c);
                double l = Mat.ln(Mat.abs(x));
                double b = l + 1;

                if (Mat.abs(b) < 1e-10)
                    throw new DivideByZeroException("Деление на ноль");

                return a / b;
            }
        }
    }

    class Program
    {
        // Тесты лежат в отдельном проекте Lab2Tests (NUnit).
        static void Main(string[] args)
        {
            Console.WriteLine("f(2)  = " + F.f(2));
            Console.WriteLine("f(-2) = " + F.f(-2));
            Console.ReadKey();
        }
    }
}
