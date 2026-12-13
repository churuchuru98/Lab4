using System;

namespace Zadanie5
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] artefakty = { 104, 208, 315, 421, 512, 630, 745, 890, 950 };

            int szukaneId = 0;
            while (true)
            {
                Console.Write("Podaj identyfikator artefaktu do wyszukania binarnego: ");
                string wejscie = Console.ReadLine();

                if (int.TryParse(wejscie, out szukaneId))
                {
                    break;
                }

                Console.WriteLine("Nieprawidłowy format. Podaj liczbę całkowitą.");
            }

            int lewy = 0;
            int prawy = artefakty.Length - 1;
            int znalezionyIndeks = -1;

            while (lewy <= prawy)
            {
                int srodek = lewy + (prawy - lewy) / 2;

                if (artefakty[srodek] == szukaneId)
                {
                    znalezionyIndeks = srodek;
                    break;
                }
                else if (artefakty[srodek] < szukaneId)
                {
                    lewy = srodek + 1;
                }
                else
                {
                    prawy = srodek - 1;
                }
            }

            if (znalezionyIndeks != -1)
            {
                Console.WriteLine("Artefakt znaleziony!");
                Console.WriteLine("Indeks elementu: " + znalezionyIndeks);
            }
            else
            {
                Console.WriteLine("Artefakt nie został znaleziony w tablicy.");
            }
        }
    }
}