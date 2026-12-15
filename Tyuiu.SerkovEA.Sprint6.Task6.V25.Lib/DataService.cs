using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Collections.Generic;

namespace Tyuiu.SerkovEA.Sprint6.Task6.V25.Lib
{
    public class DataService : ISprint6Task6V25
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] words = text.Split(
                new[] { ' ', '\n', '\r', '\t', ',', '.', '!', '?', ';', ':', '-', '(', ')', '"', '\'' },
                StringSplitOptions.RemoveEmptyEntries
            );

            List<string> res = new List<string>();

            foreach (string w in words)
            {
                if (w.IndexOf('E', StringComparison.Ordinal) >= 0)
                {
                    res.Add(w);
                }
            }

            return string.Join(" ", res);
        }
    }
}