using Tyuiu.PervuhinEY.Sprint6.Task1.V14.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task1.V14.Test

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
            double[] wait = { -2.15, -2.57, -3.00, -3.83, -11.70, 3.00, 2.19, 3.31, 2.97, 1.18, 0.03 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
