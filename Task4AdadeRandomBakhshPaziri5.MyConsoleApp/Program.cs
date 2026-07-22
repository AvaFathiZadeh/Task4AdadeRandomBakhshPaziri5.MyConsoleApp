namespace Task4AdadeRandomBakhshPaziri5.MyConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int n = rnd.Next(1, 101);

            Console.WriteLine($"Random Number: {n}");

            if (n % 5 == 0)
                Console.WriteLine($"{n}Bar 5 Bakhshpazir Ast.");
            else
                Console.WriteLine($"{n} Bar 5 Bakhshpazir Nist.");
        }
    }
}
