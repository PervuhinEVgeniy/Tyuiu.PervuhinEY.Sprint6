using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PervuhinEY.Sprint6.Task3.V10.Lib
{
    public class DataService : ISprint6Task3V10
    {
        public int[,] Calculate(int[,] matrix)
        {
            int targetRow = 4;
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                if (matrix[targetRow, j] % 2 == 0)
                {
                    matrix[targetRow, j] = 0;
                }
            }
            return matrix;
        }
    }
}
