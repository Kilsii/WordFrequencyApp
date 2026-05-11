namespace WordFrequencyApp
{
    public class FileReader
    {
        public List<string> ReadFiles(string directoryPath)
        {
            List<string> allContents = new List<string>();

            string[] files = Directory.GetFiles(directoryPath, "*.txt");

            foreach (string file in files)
            {
                string content = File.ReadAllText(file);
                allContents.Add(content);
                Console.WriteLine($"Loaded: {Path.GetFileName(file)}");
            }

            return allContents;
        }
    }
}
