using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.AfanasevAV.Sprint3.Task1.V13.Lib
{
    public class DataService : ISprint3Task1V13
    {
        public double GetMultiplySeries(double value, int startValue, int stopValue)
        {
            double multiplySeries = 1;
            while (startValue <= stopValue)
            {
                multiplySeries = multiplySeries * Math.Pow(1 / Math.Pow(value, startValue), -1);
                startValue++;
            }
            return Math.Round(multiplySeries, 3);
        }
    }
}
