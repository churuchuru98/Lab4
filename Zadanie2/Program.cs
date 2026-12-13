using System;
using System.Collections.Generic;

namespace Zadanie2
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> cennik = new Dictionary<string, int>()
            {
                { "Miecz", 100 },
                { "Tarcza", 75 },
                { "Mikstura", 20 }
            };

            Console.WriteLine("Aktualny cennik:");
            foreach (KeyValuePair<string, int> para in cennik)
            {
                Console.WriteLine("- " + para.Key + ": " + para.Value + " szt. złota");
            }

            string nowyPrzedmiot = "";
            while (true)
            {
                Console.Write("\nPodaj nazwę nowego przedmiotu: ");
                nowyPrzedmiot = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nowyPrzedmiot))
                {
                    Console.WriteLine("Nazwa przedmiotu nie może być pusta. Spróbuj ponownie.");
                    continue;
                }

                if (cennik.ContainsKey(nowyPrzedmiot))
                {
                    Console.WriteLine("Taki przedmiot już istnieje w cenniku. Podaj inną nazwę.");
                    continue;
                }

                break;
            }

            int nowaCena = 0;
            while (true)
            {
                Console.Write("Podaj cenę przedmiotu (liczba całkowita nieujemna): ");
                string wejscieCeny = Console.ReadLine();

                if (int.TryParse(wejscieCeny, out nowaCena) && nowaCena >= 0)
                {
                    break;
                }

                Console.WriteLine("Nieprawidłowa cena. Wpisz liczbę całkowitą większą lub równą 0.");
            }

            cennik.Add(nowyPrzedmiot, nowaCena);
            Console.WriteLine("Dodano przedmiot pomyślnie!");
            Console.Write("\nPodaj nazwę przedmiotu do wyszukania w cenniku: ");
            string szukanyPrzedmiot = Console.ReadLine();

            if (cennik.ContainsKey(szukanyPrzedmiot))
            {
                int cenaPrzedmiotu = cennik[szukanyPrzedmiot];
                Console.WriteLine("Przedmiot znajduje się w cenniku! Cena: " + cenaPrzedmiotu);
            }
            else
            {
                Console.WriteLine("Przedmiotu nie ma w cenniku.");
            }
            Console.WriteLine("\nZaktualizowany cennik:");
            foreach (KeyValuePair<string, int> para in cennik)
            {
                Console.WriteLine("- " + para.Key + ": " + para.Value + " szt. złota");
            }
        }
    }
}