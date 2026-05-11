using System.Text.RegularExpressions;

namespace WordFrequencyApp
{
    public class TextProcessor
    {
        public List<string> GetWords(string text)
        {
            // Split by anything that isn't a letter or digit
            string[] words = Regex.Split(text.ToLower(), @"[^a-zA-Z0-9]+");

            // Remove empty entries
            return words.Where(w => w.Length > 0).ToList();
        }
    }
}
