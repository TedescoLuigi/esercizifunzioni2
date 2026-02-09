using System.Globalization;

namespace Esercizio_8
{
    internal class Program
    {
        static string Privacy(string num)
        {
            string numTrasf = "";

            if (num.Length <= 4)
            {
                return num;
            }
            else
            {
                for (int i = 0; i < num.Length - 4; i++)
                {
                    numTrasf = numTrasf + '*';
                }

                for (int i = num.Length - 4; i < num.Length; i++)
                {
                    numTrasf = numTrasf + num[i];
                }

                return numTrasf;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 8");

            string numeroCart;

            Console.Write("Inserisci il numero della carta di credito: ");
            numeroCart = Console.ReadLine();

            Console.WriteLine($"Numero trasformato: {Privacy(numeroCart)}");
        }
    }
}