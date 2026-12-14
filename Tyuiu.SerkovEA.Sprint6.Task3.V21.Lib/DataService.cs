using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint6.Task3.V21.Lib
{
    public class DataService : ISprint6Task3V21
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] res = (int[,])matrix.Clone();
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = i + 1; j < rows; j++)
                {
                    if (res[i, 0] > res[j, 0])
                    {
                        int tmp = res[i, 0];
                        res[i, 0] = res[j, 0];
                        res[j, 0] = tmp;
                    }
                }
            }
            return res;
        }
    }
}
