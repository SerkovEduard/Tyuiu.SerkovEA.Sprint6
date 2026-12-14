using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint6.Task3.V21.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint6.Task3.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int[,] m = {
                { 26, -15, 7, 1, -4 },
                { 14, 26, 22, 17, 27 },
                { -8, 31, 22, 34, 4 },
                { -18, 16, -2, 16, 27 },
                { 5, 2, -4, 16, 15 }
            };
            int[,] res = ds.Calculate(m);
            Assert.AreEqual(-18, res[0, 0]);
            Assert.AreEqual(26, res[4, 0]);
        }
    }
}
