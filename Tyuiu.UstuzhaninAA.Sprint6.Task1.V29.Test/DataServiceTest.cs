using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.UstuzhaninAA.Sprint6.Task1.V29.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task1.V29.Test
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
                -15.44,
                -10.93,
                -6.82,
                -2.04,
                0,
                2.7,
                5.57,
                8.4,
                12.04,
                15.72,
                19.38
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
