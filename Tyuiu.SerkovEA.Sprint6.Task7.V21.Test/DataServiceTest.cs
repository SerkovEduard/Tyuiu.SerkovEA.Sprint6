using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint6.Task7.V21.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint6.Task7.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string tmp = Path.GetTempFileName();
            File.WriteAllText(tmp, "1;2;3;4;5;6;7;5\n1;2;3;4;5;6;7;9");
            int[,] res = ds.GetMatrix(tmp);
            File.Delete(tmp);
            Assert.AreEqual(5, res[0, 7]);
            Assert.AreEqual(-1, res[1, 7]);
        }
    }
}
