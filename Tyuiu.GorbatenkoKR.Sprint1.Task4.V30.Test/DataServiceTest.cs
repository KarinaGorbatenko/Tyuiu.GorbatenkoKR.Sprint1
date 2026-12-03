using Tyuiu.GorbatenkoKR.Sprint1.Task4.V30.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint1.Task4.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            var res = ds.Calculate(2, 1);

            double expected = (2 + Math.Pow(1, 3)) /
                              (Math.Pow(Math.E, 2) - 1);

            Assert.AreEqual(expected, res, 0.001);
        }

    }
}


