namespace Esercizio2
{
    internal class Program
    {
        static bool Lunghezza(string pass)
        {
            bool lunghezza;

            if (pass.Length >= 8)
            {
                lunghezza = true;
            }
            else
            {
                lunghezza = false;
            }

            return lunghezza;
        }

        static bool ControlloPassword(string pass)
        {
            string passLow;
            bool controllo;

            passLow = pass.ToLower();

            if (passLow == "password")
            {
                controllo = false;
            }
            else
            {
                controllo = true;
            }

            return controllo;
        }

        static bool ControlloSpazi(string pass)
        {

            bool controllo;

            if (pass.Contains(" "))
            {
                controllo = false;
            }
            else
            {
                controllo = true;
            }

            return controllo;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Eaercizio 2");

            string password;
            bool contrLunghezza, controlloPas, controlloSpa, controlloFinale;

            Console.Write("Inserisci la password: ");
            password = Console.ReadLine();

            contrLunghezza = Lunghezza(password);
            controlloPas = ControlloPassword(password);
            controlloSpa = ControlloSpazi(password);

            if (contrLunghezza == true && controlloPas == true && controlloSpa == true)
            {
                controlloFinale = true;
            }
            else
            {
                controlloFinale = false;
            }

            Console.WriteLine(controlloFinale);

        }
    }
}