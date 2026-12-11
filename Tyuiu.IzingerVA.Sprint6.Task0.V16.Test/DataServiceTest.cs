using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.IzingerVA.Sprint6.Task0.V16.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task0.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int x = 3;
            double res = ds.Calculate(x);
            double wait = 3.111;

            Assert.AreEqual(wait, res);
        }
    }
}
