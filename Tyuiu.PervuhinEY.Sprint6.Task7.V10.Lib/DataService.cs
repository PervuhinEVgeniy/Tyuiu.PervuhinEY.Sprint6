using System;
using System.IO;
using System.Linq;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PervuhinEY.Sprint6.Task7.V10.Lib
{
    public class DataService : ISprint6Task7V10
    {
        public int[,] GetMatrix(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Путь к файлу не указан.", nameof(path));
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Файл не найден.", path);
            }

            string[] lines = File.ReadAllLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            if (lines.Length == 0)
            {
                return new int[0, 0];
            }

            int rows = lines.Length;
            int cols = lines[0].Split(';', StringSplitOptions.TrimEntries).Length;
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';', StringSplitOptions.TrimEntries);
                if (parts.Length != cols)
                {
                    throw new FormatException($"Некорректное количество столбцов в строке {i + 1}.");
                }

                for (int j = 0; j < cols; j++)
                {
                    if (!int.TryParse(parts[j], out int value))
                    {
                        throw new FormatException($"Некорректное целое число в ячейке [{i}, {j}]: '{parts[j]}'.");
                    }

                    
                    if (i == 4 && value >= 5 && value <= 10)
                    {
                        value = 0;
                    }

                    matrix[i, j] = value;
                }
            }

            return matrix;
        }
    }
}
