using Tyuiu.GorbatenkoKR.Sprint1.Task7.V22.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint1.Task7.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            double x = 0.2;
            double y = 0.5;

            double wait = 1.282;
            var res = ds.Calculate(x, y);

            Assert.AreEqual(wait, Math.Round(res, 3));
        }
    }
}
