using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.UstuzhaninAA.Sprint6.Task0.V26.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task0.V26.Test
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
            double wait = 0.769;

            Assert.AreEqual(wait, res);
        }
    }
}
