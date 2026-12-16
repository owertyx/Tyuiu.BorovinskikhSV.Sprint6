using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task7.V21.Lib
{
    public class DataService : ISprint6Task7V21
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path)
                 .Where(line => !string.IsNullOrWhiteSpace(line))
                 .ToArray();

            char[] separators = { ';', ',' };

            int rows = lines.Length;
            int columns = lines[0].Split(separators).Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(separators);

                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j].Trim());

                    // восьмой столбец имеет индекс 7
                    if (j == 7 && matrix[i, j] != 5)
                    {
                        matrix[i, j] = -1;
                    }
                }
            }

            return matrix;
        }



    }
}
