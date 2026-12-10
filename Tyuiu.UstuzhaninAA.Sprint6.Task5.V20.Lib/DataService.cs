using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task5.V20.Lib
{
    public class DataService : ISprint6Task5V20
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            List<double> numsList = new List<double>();

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string normalized = line.Trim().Replace(',', '.');
                    if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                    {
                        val = Math.Round(val, 3);
                        if (val % 2 == 0)
                        {
                            numsList.Add(val);
                        }
                    }
                }
            }

            len = numsList.Count;
            return numsList.ToArray();
        }
    }
}
