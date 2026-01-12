using Praktika2_Variant7;
using System;
using System.Collections.Generic;
using System.Text;

namespace Praktika2_Variant7
{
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
}
