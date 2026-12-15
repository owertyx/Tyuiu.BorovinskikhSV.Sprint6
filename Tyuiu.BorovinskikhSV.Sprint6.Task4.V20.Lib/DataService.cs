using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task4.V20.Lib
{
    public class DataService : ISprint6Task4V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x - 1;
                double y;
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (Math.Sin(x) - 2 * x) / denominator + Math.Sin(x) - 3 * x + 2;
                }
                valueArray[count] = Math.Round(y, 2);
                count++;
            }
            return valueArray;
        }
    }
}
