namespace es7
{
    internal class Program
    {
        static int ContaLettere(string par, char lett)
        {
            int contatore = 0;

            par = par.ToLower();

            for (int i = 0; i < par.Length; i++)
            {

                if (par[i] == lett)
                {
                    contatore = contatore + 1;
                }

            }

            return contatore;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 7");

            string parola;
            char lettera;

            Console.Write("Inserisci una parola: ");
            parola = Console.ReadLine();

            Console.Write("Inserisci una lettera: ");
            lettera = Console.ReadLine()[0]; // metodo trovato so google per far inserire un char da tastiera

            Console.WriteLine($"Numero di {lettera}: {ContaLettere(parola, lettera)}");


        }
    }
}