using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IslamovDR.Sprint6.Task1.V3.Lib
{
    public class DataService : ISprint6Task1V3
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = 2 * x - 0.5;
                if (denom == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = 5 - 3 * x + (1 + Math.Sin(x)) / denom;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
