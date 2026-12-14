using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint6.Task7.V21.Lib
{
    public class DataService : ISprint6Task7V21
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<string[]> rows = new List<string[]>();
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                rows.Add(line.Split(new[] { ';', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries));
            }
            int rCount = rows.Count;
            int cCount = rows[0].Length;
            int[,] matrix = new int[rCount, cCount];
            for (int i = 0; i < rCount; i++)
            {
                for (int j = 0; j < cCount; j++)
                {
                    matrix[i, j] = int.Parse(rows[i][j].Trim());
                }
            }
            if (cCount > 7)
            {
                for (int i = 0; i < rCount; i++)
                {
                    if (matrix[i, 7] != 5)
                        matrix[i, 7] = -1;
                }
            }
            return matrix;
        }
    }
}
