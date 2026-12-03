using Tyuiu.IslamovDR.Sprint6.Task7.V2.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "1;2;3\n4;5;6\n7;8;9");
                int[,] res = ds.GetMatrix(path);
                int[,] wait = new int[3, 3]
                {
                    { 1, 2, 3 },
                    { 555, 5, 555 },
                    { 7, 8, 9 }
                };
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
