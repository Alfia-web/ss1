using Microsoft.VisualStudio.TestTools.UnitTesting;
using StringTask;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringTask.Program.Tests
{
    [TestClass()]
    public class LogicTests
    {
        [TestMethod()]
        public void AreUqueTest1()
        {
            string sentense = "Hello Hello";
            int index = Logic.AreUque(sentense);
            Assert.AreEqual(index, 2);
        }

        [TestMethod()]
        public void AreUqueTest2()
        {
            string sentense = "Hello";
            int index = Logic.AreUque(sentense);
            Assert.AreEqual(index, 0);
        }
    }
}