using Tyuiu.BorovinskikhSV.Sprint6.Task7.V21.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task7.V21.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask7V21Test.csv");
            File.WriteAllLines(path, new[]
            {
                "1;2;3;4;5;6;7;5;9",
                "9;8;7;6;5;4;3;2;1"
            });

            int[,] res = ds.GetMatrix(path);
            int[,] wait =
            {
                { 1, 2, 3, 4, 5, 6, 7, 5, 9 },
                { 9, 8, 7, 6, 5, 4, 3, -1, 1 }
            };

            CollectionAssert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}
