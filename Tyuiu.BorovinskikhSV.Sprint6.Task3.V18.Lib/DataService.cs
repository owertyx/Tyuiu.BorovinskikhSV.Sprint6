using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task3.V18.Lib
{
    public class DataService : ISprint6Task3V18
    {
        public int[,] Calculate(int[,] matrix)
        {

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix[i, j];
                    if (i == 3 && result[i, j] % 2 == 0)
                    {
                        result[i, j] = 0;
                    }
                }
            }
            return result;
        }
    }
        
    
}
