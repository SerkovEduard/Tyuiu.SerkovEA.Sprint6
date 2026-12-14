using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint6.Task5.V3.Lib
{
    public class DataService : ISprint6Task5V3
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] tokens = text.Split(new[] { ' ', '\n', '\r', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);
            List<double> list = new List<double>();
            foreach (string t in tokens)
            {
                string s = t.Trim().Replace(",", ".");
                if (s.Contains("."))
                {
                    double val;
                    if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                    {
                        list.Add(Math.Round(val, 3));
                    }
                }
            }
            return list.ToArray();
        }
    }
}
