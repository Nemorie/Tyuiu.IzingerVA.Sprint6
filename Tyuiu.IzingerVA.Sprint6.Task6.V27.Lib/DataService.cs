using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IzingerVA.Sprint6.Task6.V27.Lib
{
    public class DataService : ISprint6Task6V27
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string result = "";

            for (int i = 0; i < lines.Length; i++)
            {
                string[] words = lines[i].Split(
                    new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < words.Length; j++)
                {
                    if (words[j].Contains('H') || words[j].Contains('Н'))
                    {
                        if (result.Length > 0)
                        {
                            result += " ";
                        }
                        result += words[j];
                    }
                }
            }

            return result;
        }
    }
}
