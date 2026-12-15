using Tyuiu.BorovinskikhSV.Sprint6.Task5.V10.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task5.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V10.txt");
            File.WriteAllText(path, "5,1234\n0\n-3\n0\n2,5\n7");

            double[] wait = { 5.123, -3, 2.5, 7 };
            double[] res = ds.LoadFromDataFile(path);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
