using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint6.Task6.V23.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task6.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V23.txt");
            File.WriteAllLines(path, new string[]
            {
                "ainUD vngvDXy iKDOjtfsPmw LTJkHL",
                "JnYbSEpE vuNQbjP B SZSxXxQbANuka",
                "xRh udjiNne QUyWnvvc EzAqSCaJNt ",
                "rnAUGAubeiX OvCeTx hrOBJQtgjavne",
                "phe moVR b FlEqIqm MX loztCm rZUqIjv"
            });

            string res = ds.CollectTextFromFile(path);
            string wait = "iKDOjtfsPmw";

            Assert.AreEqual(wait, res);
        }
    }
}
