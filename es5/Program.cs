namespace Esercizio_5
{
    internal class Program
    {
        static bool ControlloFrase(string fra)
        {
            string fraseRipulita = fra.ToLower();
            fraseRipulita = fraseRipulita.Trim();
            string fraseContr = "", fraseRipulita2 = "";
            bool risultato;

            for (int i = 0; i < fraseRipulita.Length; i++)
            {
                if (fraseRipulita[i] == ' ')
                {
                    fraseRipulita2 = fraseRipulita2 + "";
                }
                else
                {
                    fraseRipulita2 = fraseRipulita2 + fraseRipulita[i];
                }
            }

            for (int i = fraseRipulita2.Length - 1; i >= 0; i--)
            {
                fraseContr = fraseContr + fraseRipulita2[i];
            }

            if (fraseContr == fraseRipulita2)
            {
                risultato = true;
            }
            else
            {
                risultato = false;
            }

            return risultato;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 5");

            string frase;

            Console.Write("Inserisci una frase: ");
            frase = Console.ReadLine();

            Console.WriteLine(ControlloFrase(frase));
        }
    }
}