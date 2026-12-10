using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task7.V8.Lib
{
    public class DataService : ISprint6Task7V8
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path, System.Text.Encoding.Default);
            lines = Array.FindAll(lines, line => !string.IsNullOrWhiteSpace(line));

            int rows = lines.Length;
            int columns = lines[0].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j].Trim());
                }
            }

            for (int i = 0; i < rows; i++)
            {
                if (columns > 7 && matrix[i, 7] != 5)
                {
                    matrix[i, 7] = -1;
                }
            }

            return matrix;
        }
    }
}
