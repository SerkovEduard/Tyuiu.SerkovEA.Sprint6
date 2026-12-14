using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint6.Task2.V7.Lib
{
    public class DataService : ISprint6Task2V7
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = Math.Abs(stopValue - startValue) + 1;
            double[] res = new double[len];
            for (int i = 0; i < len; i++)
            {
                int x = startValue + i;
                double den = Math.Cos(x) + 1;
                double val = den == 0 ? 0 : Math.Round(3 * x + 2 - (2 * x - x) / den, 2);
                res[i] = val;
            }
            return res;
        }
    }
}
