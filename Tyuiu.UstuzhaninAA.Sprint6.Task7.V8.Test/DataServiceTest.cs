using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint6.Task7.V8.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task7.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask7V8.csv");
            File.WriteAllLines(path, new string[]
            {
                "-14;-20;-20;19;-1;-10;-8;0;-4;-6",
                "17;6;6;4;-2;17;18;13;1;-6",
                "16;12;-17;-1;-11;17;15;-20;-3;11",
                "12;-17;-18;-4;-1;3;13;-8;-2;10",
                "-17;9;-10;-3;-16;-3;3;0;11;16",
                "-14;5;-1;-4;17;16;-9;5;-19;18",
                "-12;-4;17;0;1;14;4;-20;13;-7",
                "15;-11;15;-14;20;12;-3;2;-5;-8",
                "19;8;9;19;3;14;-1;15;16;4",
                "-5;-16;-12;18;-7;-5;-6;-4;10;0"
            });

            int[,] wait = new int[10, 10]
            {
                { -14, -20, -20,  19,  -1, -10,  -8, -1,  -4, -6 },
                {  17,   6,   6,   4,  -2,  17,  18, -1,   1, -6 },
                {  16,  12, -17,  -1, -11,  17,  15, -1,  -3, 11 },
                {  12, -17, -18,  -4,  -1,   3,  13, -1,  -2, 10 },
                { -17,   9, -10,  -3, -16,  -3,   3, -1,  11, 16 },
                { -14,   5,  -1,  -4,  17,  16,  -9,  5, -19, 18 },
                { -12,  -4,  17,   0,   1,  14,   4, -1,  13, -7 },
                {  15, -11,  15, -14,  20,  12,  -3, -1,  -5, -8 },
                {  19,   8,   9,  19,   3,  14,  -1, -1,  16,  4 },
                {  -5, -16, -12,  18,  -7,  -5,  -6, -1,  10,  0 }
            };

            int[,] res = ds.GetMatrix(path);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
