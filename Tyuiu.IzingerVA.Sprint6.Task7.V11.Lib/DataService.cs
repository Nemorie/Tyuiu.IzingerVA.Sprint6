using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IzingerVA.Sprint6.Task7.V11.Lib
{
    public class DataService : ISprint6Task7V11
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<string[]> rows = new List<string[]>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length > 0)
                {
                    string[] values = line.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < values.Length; j++)
                    {
                        values[j] = values[j].Trim();
                    }
                    rows.Add(values);
                }
            }

            int rowCount = rows.Count;
            int columnCount = rows[0].Length;
            int[,] matrix = new int[rowCount, columnCount];

            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    matrix[i, j] = Convert.ToInt32(rows[i][j]);
                }
            }

            return GetMatrix(matrix);
        }

        public int[,] GetMatrix(int[,] matrix)
        {
            int[,] result = (int[,])matrix.Clone();

            if (result.GetLength(0) > 4)
            {
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    if (result[4, j] < 0)
                    {
                        result[4, j] = 9;
                    }
                }
            }

            return result;
        }
    }
}
