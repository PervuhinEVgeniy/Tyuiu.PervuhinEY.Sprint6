using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.PervuhinEY.Sprint6.Task7.V10.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task7.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string csvContent =
                "4;19;1;2;7;19;-13;13;14;-17\n" +
                "-7;-11;-7;11;13;-5;11;-14;-7;-17\n" +
                "-11;16;0;-9;-10;2;-14;-7;6;-15\n" +
                "0;0;-14;16;16;-8;-19;-15;-13;-10\n" +
                "-18;11;18;10;-9;12;-4;10;8;-2\n" +
                "10;20;11;19;13;-8;4;-3;-15;17\n" +
                "-10;-6;-5;13;3;16;-9;-12;-1;14\n" +
                "17;10;-12;0;1;4;19;-17;6;-9\n" +
                "-9;20;-20;11;-5;15;-8;6;17;-2\n" +
                "5;-15;4;9;16;12;-12;-20;-4;14";

            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, csvContent);

            try
            {
                DataService ds = new DataService();
                int[,] actual = ds.GetMatrix(tempPath);

                int[,] expected =
                {
                    { 4, 19, 1, 2, 7, 19, -13, 13, 14, -17 },
                    { -7, -11, -7, 11, 13, -5, 11, -14, -7, -17 },
                    { -11, 16, 0, -9, -10, 2, -14, -7, 6, -15 },
                    { 0, 0, -14, 16, 16, -8, -19, -15, -13, -10 },
                    { -18, 11, 18, 0, -9, 12, -4, 0, 0, -2 },
                    { 10, 20, 11, 19, 13, -8, 4, -3, -15, 17 },
                    { -10, -6, -5, 13, 3, 16, -9, -12, -1, 14 },
                    { 17, 10, -12, 0, 1, 4, 19, -17, 6, -9 },
                    { -9, 20, -20, 11, -5, 15, -8, 6, 17, -2 },
                    { 5, -15, 4, 9, 16, 12, -12, -20, -4, 14 }
                };

                Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
                Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

                for (int i = 0; i < expected.GetLength(0); i++)
                {
                    for (int j = 0; j < expected.GetLength(1); j++)
                    {
                        Assert.AreEqual(expected[i, j], actual[i, j], $"Несовпадение в ячейке [{i}, {j}]");
                    }
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }
    }
}
