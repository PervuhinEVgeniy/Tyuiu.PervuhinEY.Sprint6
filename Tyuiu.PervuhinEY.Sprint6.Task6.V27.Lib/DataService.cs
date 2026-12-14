using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PervuhinEY.Sprint6.Task6.V27.Lib
{
    public class DataService : ISprint6Task6V27
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] words = text.Split(new char[] { ' ', '\n', '\r', '.', ',', ';', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

            StringBuilder result = new StringBuilder();

            foreach (string word in words)
            {
                if (word.Contains("H"))
                {
                    result.Append(word + " ");
                }
            }
            return result.ToString().Trim();
        }
    }
}
