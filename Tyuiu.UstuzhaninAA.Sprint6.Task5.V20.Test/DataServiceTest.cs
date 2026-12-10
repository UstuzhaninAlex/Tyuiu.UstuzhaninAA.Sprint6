using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint6.Task5.V20.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task5.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V20.txt");
            File.WriteAllLines(path, new string[]
            {
                "-17", "0", "12", "-14,32", "5", "-7,84", "12,89", "-1,57",
                "-3,64", "-13,26", "-8,91", "-17,77", "35", "-9", "13,83",
                "12,76", "8,86", "0", "-1,49", "-7"
            });

            double[] res = ds.LoadFromDataFile(path);
            double[] wait = new double[] { 0, 12, 0 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
