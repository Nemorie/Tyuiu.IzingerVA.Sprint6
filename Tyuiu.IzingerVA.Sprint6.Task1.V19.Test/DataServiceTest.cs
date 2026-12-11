using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.IzingerVA.Sprint6.Task1.V19.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task1.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5; 
            int stopValue = 5;

            double[] wait = new double[]
            {
                15.19, 11.67, 9.0, 0.0, 4.08, 1.5, -2.28, -6.52, -10.19, -12.76, -14.68
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
