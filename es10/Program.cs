namespace Esercizio_10
{
    internal class Program
    {
        static string ParolaPiuLunga(string frase)
        {
            string[] parole = frase.Split(' ');
            string parolaLunga = "";

            for (int i = 0; i < parole.Length; i++)
            {
                if (parole[i].Length > parolaLunga.Length)
                {
                    parolaLunga = parole[i];
                }
            }

            return parolaLunga;
        }

        static void Main(string[] args)
        {
            Console.Write("Inserisci una frase: ");
            string frase = Console.ReadLine();

            string risultato = ParolaPiuLunga(frase);
            Console.WriteLine($"La parola più lunga è: {risultato}");
        }
    }
}