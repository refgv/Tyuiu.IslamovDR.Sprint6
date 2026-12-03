using Tyuiu.IslamovDR.Sprint6.Task6.V24.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task6.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "First line here\nSecond line\n  Third word test");
                string res = ds.CollectTextFromFile(path);
                string wait = "First Second Third";
                Assert.AreEqual(wait, res);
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
