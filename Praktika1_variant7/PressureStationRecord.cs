using Praktika2_Variant7;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Praktika2_Variant7
{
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
}
