using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IslamovDR.Sprint6.Task5.V12.Lib
{
    public class DataService : ISprint6Task5V12
    {
        public double[] LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            List<double> result = new List<double>();
            foreach (string token in tokens)
            {
                string normalized = token.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    double rounded = Math.Round(val, 3);
                    if (Math.Abs(rounded % 5.0) > 1e-9)
                    {
                        result.Add(rounded);
                    }
                }
            }

            return result.ToArray();
        }
    }
}
