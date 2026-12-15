using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task5.V10.Lib
{
    public class DataService : ISprint6Task5V10
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] parts = text.Split(new char[] { ' ', '\t', '\r', '\n', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            List<double> list = new List<double>();
            foreach (string part in parts)
            {
                double value = Convert.ToDouble(part.Replace(',', '.'), CultureInfo.InvariantCulture);
                if (value != 0)
                {
                    list.Add(Math.Round(value, 3));
                }
            }
            return list.ToArray();
        }
    }
}
