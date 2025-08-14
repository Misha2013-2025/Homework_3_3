namespace Homework_3_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = (3 + 5 * (6 + 3) - 8 * 3 + 1) / (21 + 50 / (3 + 4 * (1 + 2)));
            Console.WriteLine($"Сумма: {a}");
            double b = ((0.25 - 0.12) * 0.81 + 0.132 - 2.7 / 3.1) / (3 / 7 + 2.97 * (8.05 - 8.1 * 6.07));
            Console.WriteLine($"Сумма: {b}");

            
            
            double c , d, e;
            Console.WriteLine("Введите значение c:");
            c = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите значение d:");
            d = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите значение e:");
            e = Convert.ToDouble(Console.ReadLine());
            double result = c + d - c * 3 * c * d + c * c / d * e - ((e + c * d / e) * (e + c * d / e));
            Console.WriteLine($"Сумма: {result}");

            double f, g, h;
            Console.WriteLine("Введите значение f:");
            f = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите значение g:");
            g = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите значение h:");
            h = Convert.ToDouble(Console.ReadLine());
            double result2 = (f * g + 7 * c) * (f * g + 7 * c) * (f * g + 7 * c) - (f * f + g * g + h * h) / g - f * g - a * (g + h) + (f * f + g * g + h * h) / (f * g + 7 * c);






        }
    }
}
