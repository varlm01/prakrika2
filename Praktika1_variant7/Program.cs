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
    
}