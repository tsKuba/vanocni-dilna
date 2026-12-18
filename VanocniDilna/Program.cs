using System.Globalization;

namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        PrintGreeting();

        List<string> gifts = LoadGifts();
        PrintGifts(gifts);
        PrintGiftCount(gifts);

        Console.ReadLine();

        static void PrintGreeting()
        {
            Console.WriteLine("Veselé Vánoce!!!");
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

        static void PrintGifts(List<string> gifts)
        {
            Console.WriteLine();
            Console.WriteLine("Seznam dárků:");

            if (gifts.Count == 0)
            {
                Console.WriteLine("Žádné dárky nebyly zadány.");
                return;
            }

            for (int i = 0; i < gifts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gifts[i]}");
            }
        }

        static void PrintGiftCount(List<string> gifts)
        {
            Console.WriteLine($"Celkem dárků: {gifts.Count}");
        }
    }
}