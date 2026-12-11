using Tyuiu.IzingerVA.Sprint6.Task7.V11.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task7.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string path = Path.GetTempFileName();
            try
            {
                string[] lines =
                {
                    "-1;2;-3;4",
                    "5;-6;7;8",
                    "1;2;3;4",
                    "-5;6;-7;8",
                    "-10;0;5;-2",
                    "-9;3;-1;6"
                };
                File.WriteAllLines(path, lines);

                DataService ds = new DataService();
                int[,] result = ds.GetMatrix(path);

                int[,] expected =
                {
                    { -1, 2, -3, 4 },
                    { 5, -6, 7, 8 },
                    { 1, 2, 3, 4 },
                    { -5, 6, -7, 8 },
                    { 9, 0, 5, 9 },
                    { -9, 3, -1, 6 }
                };

                Assert.AreEqual(expected.GetLength(0), result.GetLength(0));
                Assert.AreEqual(expected.GetLength(1), result.GetLength(1));

                for (int i = 0; i < expected.GetLength(0); i++)
                {
                    for (int j = 0; j < expected.GetLength(1); j++)
                    {
                        Assert.AreEqual(expected[i, j], result[i, j]);
                    }
                }
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
