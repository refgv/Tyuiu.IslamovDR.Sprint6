using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IslamovDR.Sprint6.Task7.V2.Lib
{
    public class DataService : ISprint6Task7V2
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToArray();

            int rows = lines.Length;
            int columns = lines[0].Split(';', StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';', StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j].Trim());
                }
            }

            if (rows > 1)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[1, j] % 2 == 0)
                    {
                        matrix[1, j] = 555;
                    }
                }
            }

            return matrix;
        }
    }
}
