using System;
using System.Globalization;
using System.Text;

namespace Praktika1_Variant7
{
    public class PressureMeasurement
    {
        public DateTime Date { get; }
        public double Height { get; }
        public int Value { get; }

        public PressureMeasurement(DateTime date, double height, int value)
        {
            Date = date;
            Height = height;
            Value = value;
        }

        public void Print()
        {
            Console.WriteLine("Создан объект:");
            Console.WriteLine($"Дата: {Date:dd.MM.yyyy}");
            Console.WriteLine($"Высота: {Height.ToString(CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Значение: {Value}");
        }
    }

    public static class PressureParser
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static PressureMeasurement Parse(string input)
        {
            var parts = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            int start = 0;
            if (parts[0].Equals("Давление", StringComparison.OrdinalIgnoreCase))
                start = 1;

            DateTime date = DateTime.ParseExact(parts[start], "dd.MM.yyyy", Inv);

            string heightStr = parts[start + 1].Replace(',', '.');
            double height = double.Parse(heightStr, Inv);

            int value = int.Parse(parts[start + 2], Inv);

            return new PressureMeasurement(date, height, value);
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Введите данные (пример):");
            Console.WriteLine("Давление 12.01.2026 120.5 760");
            Console.WriteLine("или");
            Console.WriteLine("12.01.2026 120.5 760");
            Console.WriteLine();

            string input = Console.ReadLine();

            var measurement = PressureParser.Parse(input);
            measurement.Print();
        }
    }
}
