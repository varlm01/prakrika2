using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Pipelines;
using System.Linq;
using System.Text;

namespace Praktika2_Variant7
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            ShowMenu();
            var choice = ReadChoice();

            var lines = choice == 1 ? ReadLinesFromConsole() : ReadLinesFromFile();

            var objects = ObjectProcessor.ParseAll(lines);
            ObjectProcessor.PrintAll(objects);
        }

        private static void ShowMenu()
        {
            Console.WriteLine("Практическая №2 (вариант 7).");
            Console.WriteLine("Объекты: Давление, ДавлениеРасширенное, СтанцияДавления");
            Console.WriteLine();
            Console.WriteLine("1) Ввод набора объектов строками (каждый объект с новой строки)");
            Console.WriteLine("2) Чтение набора объектов из файла");
            Console.WriteLine();
        }

        private static int ReadChoice()
        {
            Console.Write("Выбор (1/2): ");
            var s = Console.ReadLine()?.Trim();
            return s == "2" ? 2 : 1;
        }

        private static List<string> ReadLinesFromConsole()
        {
            Console.WriteLine();
            Console.WriteLine("Вводите строки. Пустая строка — завершить.");
            Console.WriteLine("Примеры:");
            Console.WriteLine("  Давление 12.01.2026 120.5 760");
            Console.WriteLine("  ДавлениеРасширенное 12.01.2026 120.5 760 60 22:15");
            Console.WriteLine("  СтанцияДавления 12.01.2026 \"Пост-1\" 760.2 true");
            Console.WriteLine();

            var lines = new List<string>();
            while (true)
            {
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    break;
                lines.Add(line);
            }

            return lines;
        }

        private static List<string> ReadLinesFromFile()
        {
            Console.Write("Путь к файлу: ");
            var path = Console.ReadLine()?.Trim() ?? "";

            var lines = FileReader.ReadNonEmptyLines(path);
            return lines.ToList();
        }
    }

    internal interface IDescribable
    {
        string Describe();
    }

    // Исходный объект (Практика 1, вариант 7)
    internal sealed class PressureMeasurement : IDescribable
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

        public string Describe()
        {
            return $"Давление: дата={Date:dd.MM.yyyy}, высота={Height.ToString(CultureInfo.InvariantCulture)}, значение={Value}";
        }
    }

    // Новый тип №1: добавили влажность (int) и время (HH:mm)
    internal sealed class PressureMeasurementExtended : IDescribable
    {
        public DateTime Date { get; }
        public double Height { get; }
        public int Value { get; }
        public int Humidity { get; }
        public TimeSpan Time { get; }

        public PressureMeasurementExtended(DateTime date, double height, int value, int humidity, TimeSpan time)
        {
            Date = date;
            Height = height;
            Value = value;
            Humidity = humidity;
            Time = time;
        }

        public string Describe()
        {
            return $"ДавлениеРасширенное: дата={Date:dd.MM.yyyy}, высота={Height.ToString(CultureInfo.InvariantCulture)}, значение={Value}, влажность={Humidity}, время={Time:hh\\:mm}";
        }
    }

    // Новый тип №2: станция измерения + среднее давление + флаг (bool)
    internal sealed class PressureStationRecord : IDescribable
    {
        public DateTime Date { get; }
        public string StationName { get; }
        public double AveragePressure { get; }
        public bool Calibrated { get; }
        public PressureStationRecord(DateTime date, string stationName, double averagePressure, bool calibrated)
        {
            Date = date;
            StationName = stationName;
            AveragePressure = averagePressure;
            Calibrated = calibrated;
        }

        public string Describe()
        {
            return $"СтанцияДавления: дата={Date:dd.MM.yyyy}, станция=\"{StationName}\", среднее={AveragePressure.ToString(CultureInfo.InvariantCulture)}, калибрована={Calibrated}";
        }
    }

    internal static class ObjectProcessor
    {
        public static List<IDescribable> ParseAll(IEnumerable<string> lines)
        {
            return lines.Select(ParseOne).ToList();
        }

        public static void PrintAll(IEnumerable<IDescribable> objects)
        {
            Console.WriteLine();
            Console.WriteLine("Результат:");
            foreach (var obj in objects)
                Console.WriteLine(obj.Describe());
        }

        private static IDescribable ParseOne(string line)
        {
            var tokens = Tokenizer.Tokenize(line);
            if (tokens.Count == 0)
                throw new ArgumentException("Empty line");

            var type = tokens[0];
            var props = tokens.Skip(1).ToList();

            return Factory.Create(type, props);
        }
    }

    internal static class Factory
    {
        public static IDescribable Create(string type, List<string> props)
        {
            type = type.Trim().ToLowerInvariant();

            if (type == "давление")
                return CreatePressure(props);

            if (type == "давлениерасширенное")
                return CreateExtended(props);

            if (type == "станциядавления")
                return CreateStation(props);

            throw new ArgumentException("Unknown type");
        }

        private static IDescribable CreatePressure(List<string> p)
        {
            var date = Parse.Date(p[0]);
            var height = Parse.Double(p[1]);
            var value = Parse.Int(p[2]);

            return new PressureMeasurement(date, height, value);
        }

        private static IDescribable CreateExtended(List<string> p)
        {
            var date = Parse.Date(p[0]);
            var height = Parse.Double(p[1]);
            var value = Parse.Int(p[2]);
            var humidity = Parse.Int(p[3]);
            var time = Parse.Time(p[4]);

            return new PressureMeasurementExtended(date, height, value, humidity, time);
        }

        private static IDescribable CreateStation(List<string> p)
        {
            var date = Parse.Date(p[0]);
            var station = p[1];
            var avg = Parse.Double(p[2]);
            var calibrated = Parse.Bool(p[3]);

            return new PressureStationRecord(date, station, avg, calibrated);
        }
    }

    internal static class FileReader
    {
        public static IEnumerable<string> ReadNonEmptyLines(string path)
        {
            return File.ReadLines(path, Encoding.UTF8)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l));
        }
    }

    internal static class Tokenizer
    {
        public static List<string> Tokenize(string input)
        {
            var tokens = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (!inQuotes && char.IsWhiteSpace(c))
                {
                    if (sb.Length > 0)
                    {
                        tokens.Add(sb.ToString());
                        sb.Clear();
                    }
                    continue;
                }

                sb.Append(c);
            }

            if (sb.Length > 0)
                tokens.Add(sb.ToString());

            return tokens;
        }

    }
    internal static class Parse
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static DateTime Date(string s)
        {
            return DateTime.ParseExact(s, "dd.MM.yyyy", Inv);
        }

        public static TimeSpan Time(string s)
        {
            return TimeSpan.ParseExact(s, "hh\\:mm", Inv);
        }

        public static int Int(string s)
        {
            return int.Parse(s, Inv);
        }

        public static double Double(string s)
        {
            s = s.Replace(',', '.');
            return double.Parse(s, Inv);
        }

        public static bool Bool(string s)
        {
            s = s.Trim().ToLowerInvariant();
            if (s == "true" || s == "1" || s == "да")
                return true;
            if (s == "false" || s == "0" || s == "нет")
                return false;

            throw new ArgumentException("Bad bool");
        }
    }
}