using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IslamovDR.Sprint6.Task2.V2.Lib
{
    public class DataService : ISprint6Task2V2
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = 3 * x + 0.5;
                if (denom == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = Math.Sin(x) + (2.0 / denom) - 2 * Math.Cos(x) * 2 * x;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
