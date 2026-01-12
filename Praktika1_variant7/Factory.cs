using Praktika2_Variant7;
using System;
using System.Collections.Generic;
using System.Text;

namespace Praktika2_Variant7
{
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
}
