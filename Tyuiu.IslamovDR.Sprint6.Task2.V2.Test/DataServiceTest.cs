using Tyuiu.IslamovDR.Sprint6.Task2.V2.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task2.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { 6.49, -9.88, -12.26, -4.6, 0.52, 4.0, -0.75, 4.55, 12.23, 9.86, -6.5 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
