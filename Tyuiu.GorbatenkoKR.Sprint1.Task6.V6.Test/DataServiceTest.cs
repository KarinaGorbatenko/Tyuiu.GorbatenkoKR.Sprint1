using Tyuiu.GorbatenkoKR.Sprint1.Task6.V6.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint1.Task6.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidString()
        {
            string strTest = "Привет мир студент";

            DataService ds = new DataService();

            string res = ds.DeleteFirstLetter(strTest);

            string wait = "ривет ир тудент";

            Assert.AreEqual(wait, res);
        }
    }
}
