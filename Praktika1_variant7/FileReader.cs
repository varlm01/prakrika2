using Praktika2_Variant7;
using System;
using System.Collections.Generic;
using System.Text;

namespace Praktika2_Variant7
{
    internal static class FileReader
    {
        public static IEnumerable<string> ReadNonEmptyLines(string path)
        {
            return File.ReadLines(path, Encoding.UTF8)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l));
        }
    }
}
