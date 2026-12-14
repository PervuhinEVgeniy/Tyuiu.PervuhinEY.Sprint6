using Tyuiu.PervuhinEY.Sprint6.Task5.V5.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task5.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new string[] { "1", "2", "3", "4", "5", "6,5" });

            double[] expected = { 2, 4 };
            double[] actual = ds.LoadFromDataFile(tempPath);

            CollectionAssert.AreEqual(expected, actual);
            File.Delete(tempPath);
        }
    }
}
