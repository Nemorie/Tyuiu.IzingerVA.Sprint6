using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint6.Task5.V20.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task5.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                string[] lines =
                {
                    "-17", "0", "12", "-14,32", "5",
                    "-7,84", "12,89", "-1,57", "-3,64", "-13,26",
                    "-8,91", "-17,77", "35", "-9", "13,83",
                    "12,76", "8,86", "4", "-1,49", "-7"
                };

                File.WriteAllLines(path, lines);

                double[] res = ds.LoadFromDataFile(path);

                double[] expected = { 0, 12, 4 };

                CollectionAssert.AreEqual(expected, res);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
