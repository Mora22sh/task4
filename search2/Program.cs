namespace search2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                CheckVowels("sky");
                Console.WriteLine("String has vowels.");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        static void CheckVowels(string text)
        {
            if (!(text.Contains("a") || text.Contains("e") ||
                  text.Contains("i") || text.Contains("o") ||
                  text.Contains("u")))
            {
                throw new Exception("No vowels found!");
            }
        }
    }
}
