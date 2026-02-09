namespace esercizistringhefunzioni
{
    internal class Program
    {
        static string Acronimo(string n)
        {
            string acronimo = "";

            for (int i = 0; i < n.Length; i++)
            {
                if (i == 0)
                {
                    acronimo = acronimo + n[i];
                }
                else if (n[i - 1] == ' ')
                {
                    acronimo = acronimo + n[i];
                }
            }

            return acronimo;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 1");

            string nome, acronimoFin;

            Console.WriteLine("Inserisisci un un nome di un ente: ");

            nome = Console.ReadLine();

            acronimoFin = Acronimo(nome);

            Console.WriteLine(acronimoFin.ToUpper());
        }
    }
}
