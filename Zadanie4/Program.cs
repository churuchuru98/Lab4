using System;

namespace Zadanie4
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] artefakty = { 104, 208, 315, 104, 421, 512, 208, 630 };

            int szukaneId = 0;
            while (true)
            {
                Console.Write("Podaj identyfikator artefaktu: ");
                string wejscie = Console.ReadLine();

                if (int.TryParse(wejscie, out szukaneId))
                {
                    break;
                }

                Console.WriteLine("Nieprawidłowy format. Podaj liczbę całkowitą.");
            }

            int indeksPierwszego = -1;
            int liczbaWystapien = 0;

            for (int i = 0; i < artefakty.Length; i++)
            {
                if (artefakty[i] == szukaneId)
                {
                    if (indeksPierwszego == -1)
                    {
                        indeksPierwszego = i;
                    }
                    liczbaWystapien++;
                }
            }

            if (indeksPierwszego != -1)
            {
                Console.WriteLine("Artefakt znaleziony!");
                Console.WriteLine("Indeks pierwszego wystąpienia: " + indeksPierwszego);
                Console.WriteLine("Liczba wystąpień: " + liczbaWystapien);
            }
            else
            {
                Console.WriteLine("Artefakt nie został znaleziony.");
            }
        }
    }
}
