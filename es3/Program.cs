namespace Esercizio_3
{
    internal class Program
    {

        static string TrasformaFrase(string fra)
        {
            string fraseMin = fra.ToLower(), fraseMa = fra.ToUpper(), risultato = "";

            char[] fraseMinChar = fraseMin.ToCharArray();
            char[] fraseMaChar = fraseMa.ToCharArray();

            for (int i = 0; i < fraseMinChar.Length; i++)
            {
                if (i == 0)
                {
                    fraseMinChar[i] = fraseMaChar[i];
                }
                else if (fraseMinChar[i - 1] == ' ')
                {
                    fraseMinChar[i] = fraseMaChar[i];
                }
            }

            for (int i = 0; i < fraseMinChar.Length; i++)  //for che ricostruisce la stringa oppure usare risultato = new string(fraseMinchar)
            {

                risultato = risultato + fraseMinChar[i];

            }


            return risultato;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 3");

            string frase, fraseFinale;

            Console.Write("Inserisci una frase: ");
            frase = Console.ReadLine();

            Console.WriteLine($"Frase Finsale: {fraseFinale = TrasformaFrase(frase)}");

        }
    }
}