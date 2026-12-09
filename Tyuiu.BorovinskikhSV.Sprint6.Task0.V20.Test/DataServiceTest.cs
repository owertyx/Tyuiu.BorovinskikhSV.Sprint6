using Tyuiu.BorovinskikhSV.Sprint6.Task0.V20.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task0.V20.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(3);
            double wait = 9.037;

            Assert.AreEqual(wait, res);
        }
    }
}
