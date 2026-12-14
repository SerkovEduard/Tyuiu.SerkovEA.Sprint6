using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint6.Task1.V9.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint6.Task1.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            Assert.AreEqual(11, res.Length);
            Assert.AreEqual(-19.62, res[0]);
        }
    }
}
