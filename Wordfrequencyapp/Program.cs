namespace WordFrequencyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter directory path: ");
            string path = Console.ReadLine();

            if (!Directory.Exists(path))
            {
                Console.WriteLine("Directory not found.");
                return;
            }

            FileReader reader = new FileReader();
            TextProcessor processor = new TextProcessor();
            WordCounter counter = new WordCounter();

            List<string> contents = reader.ReadFiles(path);

            Dictionary<string, int> totalFrequencies = new Dictionary<string, int>();

            foreach (string content in contents)
            {
                List<string> words = processor.GetWords(content);
                Dictionary<string, int> freq = counter.Count(words);

                // Merge into total
                foreach (var pair in freq)
                {
                    if (totalFrequencies.ContainsKey(pair.Key))
                        totalFrequencies[pair.Key] += pair.Value;
                    else
                        totalFrequencies[pair.Key] = pair.Value;
                }
            }

            // Display sorted by frequency descending
            Console.WriteLine("\n--- Word Frequencies ---");
            foreach (var pair in totalFrequencies.OrderByDescending(p => p.Value))
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
        }
    }
}
