using Praktika2_Variant7;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Praktika2_Variant7
{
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
}
