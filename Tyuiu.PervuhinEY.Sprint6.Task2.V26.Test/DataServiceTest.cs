using Tyuiu.PervuhinEY.Sprint6.Task2.V26.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task2.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int startvalue = -5;
            int stopvalue = 5;
            double[] res = ds.GetMassFunction(startvalue, stopvalue);
            double[] wait = { 8.04, 6.68, 4.84, 1.76, 0.45, 0.50, -0.87, -2.42, -3.88, -6.83, -8.88 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
