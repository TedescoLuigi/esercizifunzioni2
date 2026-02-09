namespace Esercizio_9
{
    internal class Program
    {
        static string Inverti(string fra)
        {
            string[] fraArray = fra.Split();
            string[] fraFinArray = new string[fraArray.Length];

            for (int i = 0; i < fraArray.Length; i++)
            {
                fraFinArray[i] = fraArray[fraArray.Length - 1 - i];
            }

            string fraFin = string.Join(" ", fraFinArray);

            return fraFin;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 9");

            string frase;

            Console.Write("Inserisci una frase: ");
            frase = Console.ReadLine();

            Console.WriteLine($"Frase invertita: {Inverti(frase)}");
        }
    }
}