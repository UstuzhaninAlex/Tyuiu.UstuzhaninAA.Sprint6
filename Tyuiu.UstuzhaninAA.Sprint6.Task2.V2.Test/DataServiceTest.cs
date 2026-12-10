using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.UstuzhaninAA.Sprint6.Task2.V2.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task2.V2.Test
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
                6.56,
                -9.85,
                -12.31,
                -2.81,
                0.56,
                4.0,
                -0.75,
                4.54,
                12.23,
                9.86,
                -3.67
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
