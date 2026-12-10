using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task3.V22.Lib
{
    public class DataService : ISprint6Task3V22
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            int[,] resultMatrix = (int[,])matrix.Clone();

            for (int j = 0; j < columns; j++)
            {
                if (resultMatrix[0, j] % 2 == 0)
                {
                    resultMatrix[0, j] = 0;
                }
            }

            return resultMatrix;
        }
    }
}
