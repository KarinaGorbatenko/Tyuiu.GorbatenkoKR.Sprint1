using Tyuiu.GorbatenkoKR.Sprint1.Task3.V5.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint1.Task3.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double result = ds.DistanceLength(120, 3.5);
            Assert.AreEqual(420, result);
        }
    }
}