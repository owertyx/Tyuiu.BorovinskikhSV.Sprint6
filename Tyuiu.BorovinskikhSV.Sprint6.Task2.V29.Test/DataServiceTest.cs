using Tyuiu.BorovinskikhSV.Sprint6.Task2.V29.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task2.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);

            double[] wait = { 28.05, 22.27, 17.01, 12.35, 7.51, 0, 1.62, -7.03, -12.99, -17.55, -21.43 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
