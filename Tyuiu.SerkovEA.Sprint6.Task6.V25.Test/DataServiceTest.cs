using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint6.Task6.V25.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint6.Task6.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            string tmp = Path.GetTempFileName();
            File.WriteAllText(tmp, "Hello Test Example QybRwHOetJ");

            string res = ds.CollectTextFromFile(tmp);
            File.Delete(tmp);

            Assert.AreEqual("Example", res);
        }
    }
}