using System;

namespace Zadanie6
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] mapa = {
                { 5,  0, 12,  3 },
                { 8, 15,  2,  0 },
                { 4,  7, 20,  6 }
            };

            Console.WriteLine("Mapa złota:");
            for (int wiersz = 0; wiersz < mapa.GetLength(0); wiersz++)
            {
                for (int kolumna = 0; kolumna < mapa.GetLength(1); kolumna++)
                {
                    Console.Write(mapa[wiersz, kolumna].ToString().PadLeft(4) + " ");
                }
                Console.WriteLine();
            }

            int liczbaWierszy = mapa.GetLength(0);
            int liczbaKolumn = mapa.GetLength(1);
            Console.WriteLine("\nLiczba wierszy: " + liczbaWierszy);
            Console.WriteLine("Liczba kolumn: " + liczbaKolumn);

            int sumaZlota = 0;
            int maxWartosc = mapa[0, 0];
            int maxWiersz = 0;
            int maxKolumna = 0;

            for (int wiersz = 0; wiersz < liczbaWierszy; wiersz++)
            {
                for (int kolumna = 0; kolumna < liczbaKolumn; kolumna++)
                {
                    int aktualnaWartosc = mapa[wiersz, kolumna];
                    sumaZlota += aktualnaWartosc;

                    if (aktualnaWartosc > maxWartosc)
                    {
                        maxWartosc = aktualnaWartosc;
                        maxWiersz = wiersz;
                        maxKolumna = kolumna;
                    }
                }
            }

            Console.WriteLine("Łączna ilość złota na mapie: " + sumaZlota);
            Console.WriteLine("Największa wartość złota: " + maxWartosc);
            Console.WriteLine("Pozycja największej wartości -> Wiersz: " + maxWiersz + ", Kolumna: " + maxKolumna);
        }
    }
}
