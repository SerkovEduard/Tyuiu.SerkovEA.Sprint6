using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint6.Task0.V1.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint6.Task0.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            Assert.AreEqual(0.103, res);
        }
    }
}
