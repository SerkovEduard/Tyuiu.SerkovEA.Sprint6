using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint6.Task0.V1.Lib
{
    public class DataService : ISprint6Task0V1
    {
        public double Calculate(int x)
        {
            double y = (double)x / (Math.Pow(x, 3) + 2);
            return Math.Round(y, 3);
        }
    }
}
