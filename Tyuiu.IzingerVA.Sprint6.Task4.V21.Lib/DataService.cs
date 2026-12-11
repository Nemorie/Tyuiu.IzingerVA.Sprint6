using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IzingerVA.Sprint6.Task4.V21.Lib
{
    public class DataService : ISprint6Task4V21
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] res = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 1;

                if (denominator == 0)
                {
                    res[index] = 0;
                }
                else
                {
                    double f = (2.0 * Math.Cos(x) + 2.0) / denominator + Math.Cos(x) - 5.0 * x + 3.0;
                    res[index] = Math.Round(f, 2);
                }

                index++;
            }

            return res;
        }
    }
}
