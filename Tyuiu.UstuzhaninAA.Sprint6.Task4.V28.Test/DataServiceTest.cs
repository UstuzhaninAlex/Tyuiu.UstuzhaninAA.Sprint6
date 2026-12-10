using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.UstuzhaninAA.Sprint6.Task4.V28.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task4.V28.Test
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

            double[] valueWaitArray = new double[]
            {
                -11.22,
                -8.65,
                1.24,
                -6.47,
                -2.98,
                1.00,
                1.82,
                5.55,
                6.99,
                7.74,
                9.03
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
