namespace Esercizio_6
{
    internal class Program
    {
        static string Trasformazione(string fra)
        {
            string fraTrasf = fra.ToLower();
            fraTrasf = fraTrasf.Trim();
            string fraTrasf2 = "";

            for (int i = 0; i < fraTrasf.Length; i++)
            {
                if (fraTrasf[i] == ' ')
                {
                    fraTrasf2 = fraTrasf2 + "-";
                }
                else
                {
                    fraTrasf2 = fraTrasf2 + fraTrasf[i];
                }
            }

            return fraTrasf2;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 6");

            string frase;

            Console.Write("Inserisci una frase: ");
            frase = Console.ReadLine();

            Console.WriteLine($"Frase finale: '{Trasformazione(frase)}'");
        }
    }
}