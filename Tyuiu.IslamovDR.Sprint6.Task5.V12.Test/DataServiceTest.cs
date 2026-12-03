using Tyuiu.IslamovDR.Sprint6.Task5.V12.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task5.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "5\n12.3456\n10\n-3.2\n0\n7");
                double[] res = ds.LoadFromDataFile(path);
                double[] wait = { 12.346, -3.2, 7 };
                CollectionAssert.AreEqual(wait, res);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
