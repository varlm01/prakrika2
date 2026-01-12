using Praktika2_Variant7;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Praktika2_Variant7
{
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
