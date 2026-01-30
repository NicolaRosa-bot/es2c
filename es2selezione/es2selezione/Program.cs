// See https://aka.ms/new-console-template for more information
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int difficolta;
            int numeroSegreto;
            int tentativi;
            int scelta;
            bool vinto = false;

            Console.WriteLine("Inserisci un numero da 1 a 3 per la difficoltà:");
            difficolta = int.Parse(Console.ReadLine());

            if (difficolta < 1 || difficolta > 3)
            {
                Console.WriteLine("Numero non valido");
                return;
            }

            Random rnd = new Random();

            if (difficolta == 1)
            {
                numeroSegreto = rnd.Next(1, 6); 
                tentativi = 3;
            }
            else if (difficolta == 2)
            {
                numeroSegreto = rnd.Next(1, 11); 
                tentativi = 5;
            }
            else
            {
                numeroSegreto = rnd.Next(1, 21); 
                tentativi = 7;
            }

            for (int i = tentativi; i > 0; i--)
            {
                Console.WriteLine("Inserisci un numero:");
                scelta = int.Parse(Console.ReadLine());

                if (scelta > numeroSegreto)
                {
                    Console.WriteLine($"NUMERO TROPPO ALTO, HAI A DISPOSIZIONE ANCORA {i - 1} TENTATIVI");
                }
                else if (scelta < numeroSegreto)
                {
                    Console.WriteLine($"NUMERO TROPPO BASSO, HAI A DISPOSIZIONE ANCORA {i - 1} TENTATIVI");
                }
                else
                {
                    Console.WriteLine("NUMERO ESATTO");
                    vinto = true;
                    break;
                }
            }

            if (!vinto)
            {
                Console.WriteLine($"GAME OVER");
            }
        }
    }
}
