using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint6.Task4.V11.Lib
{
    public class DataService : ISprint6Task4V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = Math.Abs(stopValue - startValue) + 1;
            double[] res = new double[len];
            for (int i = 0; i < len; i++)
            {
                int x = startValue + i;
                double den = 2 - 2 * x;
                double val = den == 0 ? 0 : Math.Round(Math.Cos(x) + Math.Sin(x) / den - 4 * x, 2);
                res[i] = val;
            }
            return res;
        }
    }
}
