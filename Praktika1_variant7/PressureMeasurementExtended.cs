using Praktika2_Variant7;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Praktika2_Variant7
{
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
}
