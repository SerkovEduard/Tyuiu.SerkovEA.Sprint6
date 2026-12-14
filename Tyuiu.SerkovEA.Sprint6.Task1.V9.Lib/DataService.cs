using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint6.Task1.V9.Lib
{
    public class DataService : ISprint6Task1V9
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = Math.Abs(stopValue - startValue) + 1;
            double[] res = new double[len];
            for (int i = 0; i < len; i++)
            {
                int x = startValue + i;
                double den = Math.Sin(x) + 1;
                double val = den == 0 ? 0 : Math.Round(2 * x - 4 + (2 * x - 1) / den, 2);
                res[i] = val;
            }
            return res;
        }
    }
}
