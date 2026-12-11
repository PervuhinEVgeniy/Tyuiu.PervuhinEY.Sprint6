using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PervuhinEY.Sprint6.Task1.V14.Lib
{
    public class DataService : ISprint6Task1V14
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {

            int count = stopValue - startValue + 1;
            double[] res = new double[count];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Cos(x) + x == 0)
                {
                    res[index] = 0;
                }
                else
                {
                    res[index] = Math.Round((((2 * x + 6) / (Math.Cos(x) + x)) - 3), 2);
                }
                index++;
            }
            return res;
        }
    }
}

