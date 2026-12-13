using System;
using System.Collections.Generic;

namespace Zadanie3
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> plecak = new List<string>() { "Miecz", "Mikstura", "Mapa" };
            Console.WriteLine("Zawartość plecaka:");
            foreach (string przedmiot in plecak)
            {
                Console.WriteLine("- " + przedmiot);
            }
            Console.WriteLine("Liczba przedmiotów: " + plecak.Count);
            string nowyPrzedmiot = "";
            while (true)
            {
                Console.Write("\nPodaj nazwę przedmiotu do dodania: ");
                nowyPrzedmiot = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(nowyPrzedmiot))
                {
                    break;
                }

                Console.WriteLine("Nazwa nie może być pusta. Spróbuj ponownie.");
            }

            plecak.Add(nowyPrzedmiot);
            Console.WriteLine("Dodano: " + nowyPrzedmiot);

            string przedmiotDoUsuniecia = "";
            while (true)
            {
                Console.Write("\nPodaj nazwę przedmiotu do usunięcia: ");
                przedmiotDoUsuniecia = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(przedmiotDoUsuniecia))
                {
                    break;
                }

                Console.WriteLine("Nazwa nie może być pusta. Spróbuj ponownie.");
            }

            bool czyUsunieto = plecak.Remove(przedmiotDoUsuniecia);
            if (czyUsunieto)
            {
                Console.WriteLine("Przedmiot '" + przedmiotDoUsuniecia + "' został pomyślnie usunięty.");
            }
            else
            {
                Console.WriteLine("Przedmiot '" + przedmiotDoUsuniecia + "' nie znajduje się w plecaku.");
            }
            
            Console.WriteLine("\nAktualna zawartość plecaka:");
            foreach (string przedmiot in plecak)
            {
                Console.WriteLine("- " + przedmiot);
            }
            Console.WriteLine("Aktualna liczba przedmiotów: " + plecak.Count);
        }
    }
}
