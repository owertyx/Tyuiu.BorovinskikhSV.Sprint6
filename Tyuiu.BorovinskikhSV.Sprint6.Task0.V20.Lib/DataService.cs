using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task0.V20.Lib
{
    public class DataService : ISprint6Task0V20
    {
        public double Calculate(int x)
        {
            double den = Math.Pow(x, 3);

            if (den == 0)
            {
                return 0;
            }

            double y = (3 * Math.Pow(x, 4) + 1) / den;
            return Math.Round(y, 3);
        }
    }
}
