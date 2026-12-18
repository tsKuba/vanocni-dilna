namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        PrintGreeting();

        static void PrintGreeting()
        {
            Console.WriteLine("Veselé Vánoce!");
        }

        static List<string> LoadGifts()
        {
            List<string> gifts = new List<string>();
            Console.WriteLine("Co Ježíšek nadělí? (Prázdný řádek ukončí zadávání.)");
            while (true)
            {
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                gifts.Add(input.Trim());
            }

            return gifts;
        }
    }
}