using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.AfanasevAV.Sprint3.Task7.V4.Lib
{
    public class DataService : ISprint3Task7V4
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray;
            int len = (stopValue - startValue) + 1;
            valueArray = new double[len];
            double y;
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Cos(x) + x == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    y = ((2 * x + 6) / (Math.Cos(x) + x)) - 3;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
