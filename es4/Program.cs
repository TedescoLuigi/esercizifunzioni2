namespace Esercizio_4
{
    internal class Program
    {

        static string TrasformaFase(string fra)
        {
            string fraMin = fra.ToLower(), fraseFin = "";

            for (int i = 0; i < fra.Length; i++)
            {

                if (fraMin[i] == 'a' || fraMin[i] == 'e' || fraMin[i] == 'i' || fraMin[i] == 'o' || fraMin[i] == 'u')
                {
                    fraseFin = fraseFin + "";
                }
                else
                {
                    fraseFin = fraseFin + fraMin[i];
                }
            }

            return fraseFin;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 4");

            string frase, fraseFinale;

            Console.Write("Inserisci una frase: ");
            frase = Console.ReadLine();

            Console.WriteLine($"Frase finale: {fraseFinale = TrasformaFase(frase)}");
        }
    }
}