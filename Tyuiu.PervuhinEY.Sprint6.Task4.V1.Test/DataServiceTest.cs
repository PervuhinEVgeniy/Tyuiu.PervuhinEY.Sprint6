using Tyuiu.PervuhinEY.Sprint6.Task4.V1.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task4.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;
            double[] res = ds.GetMassFunction(startValue, stopValue);
            double[] wait = { -12.18, 16.03, 18.87, 4.96, -9.99, -2.00, 2.16, -7.54, -22.76, -20.45, 7.77 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
