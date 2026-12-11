using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IzingerVA.Sprint6.Task2.V25.Lib
{
    public class DataService : ISprint6Task2V25
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] res = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) - 2;

                if (denominator == 0)
                {
                    res[index] = 0;
                }
                else
                {
                    double f = (5.0 * x + 2.5) / denominator + 2.0;
                    res[index] = Math.Round(f, 2);
                }

                index++;
            }

            return res;
        }
    }
}
