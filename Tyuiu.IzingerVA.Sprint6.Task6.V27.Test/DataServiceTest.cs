using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint6.Task6.V27.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task6.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                string[] lines =
                {
                    "Hello world How",
                    "test Happy day"
                };

                File.WriteAllLines(path, lines);

                string result = ds.CollectTextFromFile(path);
                string expected = "Hello How Happy";

                Assert.AreEqual(expected, result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
