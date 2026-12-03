using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.IslamovDR.Sprint6.Task6.V24.Lib
{
    public class DataService : ISprint6Task6V24
    {
        public string CollectTextFromFile(string path)
        {
            List<string> firstWords = new List<string>();
            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                    {
                        string[] parts = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length > 0)
                        {
                            firstWords.Add(parts[0]);
                        }
                    }
                }
            }

            return string.Join(" ", firstWords);
        }
    }
}
