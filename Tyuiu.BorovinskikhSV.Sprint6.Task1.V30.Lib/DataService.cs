using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task1.V30.Lib
{
    public class DataService : ISprint6Task1V30
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double den = Math.Cos(x) - 2 * x;
                double y;

                if (den == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (2 * x - 3) / den + 5 * x - 6;
                }

                valueArray[count] = Math.Round(y, 2);
                count++;
            }

            return valueArray;
        }
    }
}
