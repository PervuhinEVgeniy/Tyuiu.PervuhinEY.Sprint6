using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PervuhinEY.Sprint6.Task2.V26.Lib
{
    public class DataService : ISprint6Task2V26
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] res = new double[count];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                
                    res[index] = Math.Round((Math.Sin(x) + (Math.Cos(2*x) / 2) - 1.5 * x), 2);
                index++;
               
            }
            return res;
        }
    }
}
