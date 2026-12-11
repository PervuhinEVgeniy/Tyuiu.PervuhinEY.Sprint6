using Tyuiu.PervuhinEY.Sprint6.Task3.V10.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task3.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = {
                { 1, 1 },
                { 1, 1 },
                { 1, 1 },
                { 1, 1 },
                { 2, 3 }  
            };

            int[,] expected = {
                { 1, 1 },
                { 1, 1 },
                { 1, 1 },
                { 1, 1 },
                { 0, 3 }  
            };

            int[,] actual = ds.Calculate(matrix);
            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
