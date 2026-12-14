using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint6.Task5.V3.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint6.Task5.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string tmp = Path.GetTempFileName();
            File.WriteAllText(tmp, "-4,5 12,33 7");
            double[] res = ds.LoadFromDataFile(tmp);
            File.Delete(tmp);
            Assert.AreEqual(2, res.Length);
            Assert.AreEqual(-4.5, res[0]);
        }
    }
}
