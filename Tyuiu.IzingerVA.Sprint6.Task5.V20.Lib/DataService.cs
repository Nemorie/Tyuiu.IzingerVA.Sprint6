using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IzingerVA.Sprint6.Task5.V20.Lib
{
    public class DataService : ISprint6Task5V20
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] tokens = text.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            List<double> result = new List<double>();

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i].Replace(',', '.');
                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    double rounded = Math.Round(value, 3);
                    if (rounded % 2 == 0)
                    {
                        result.Add(rounded);
                    }
                }
            }

            return result.ToArray();
        }
    }
}
