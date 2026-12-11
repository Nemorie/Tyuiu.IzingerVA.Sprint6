using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IzingerVA.Sprint6.Task1.V19.Lib
{
    public class DataService : ISprint6Task1V19
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] res = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 2;

                if (denominator == 0)
                {
                    res[index] = 0;
                }
                else
                {
                    double f = Math.Cos(x) + Math.Cos(x) / denominator - 3.0 * x;
                    res[index] = Math.Round(f, 2);
                }

                index++;
            }

            return res;
        }
    }
}
