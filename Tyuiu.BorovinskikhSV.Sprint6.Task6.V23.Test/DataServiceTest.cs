using Tyuiu.BorovinskikhSV.Sprint6.Task6.V23.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task6.V23.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V23.txt");
            File.WriteAllText(path, "The sun is bright\nmessage here\nno match");

            string wait = "sun is message";
            string res = ds.CollectTextFromFile(path);

            Assert.AreEqual(wait, res);
        }
    }
}
