using Tyuiu.GorbatenkoKR.Sprint1.Task2.V23.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint1.Task2.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            int res = ds.ConvertMinutesToSeconds(5);

            Assert.AreEqual(300, res);
        }
    }
}

