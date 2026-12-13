using System;

namespace Zadanie1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] zlotoWTurach = { 5, 12, 0, 8, 15 };
            Console.WriteLine("Liczba tur: " + zlotoWTurach.Length);
            Console.WriteLine("\nZawartosc tablicy (pętla for):");
            for (int i = 0; i < zlotoWTurach.Length; i++)
            {
                Console.WriteLine("Tura " + (i + 1) + ": " + zlotoWTurach[i] + " szt. złota");
            }

            int sumaZlota = 0;
            int turyZDuzaIloscia = 0;

            for (int i = 0; i < zlotoWTurach.Length; i++)
            {
                sumaZlota += zlotoWTurach[i];
                if (zlotoWTurach[i] >= 10)
                {
                    turyZDuzaIloscia++;
                }
            }

            Console.WriteLine("\nŁączna ilość zdobytego złota: " + sumaZlota);

            double sredniaZlota = (double)sumaZlota / zlotoWTurach.Length;
            Console.WriteLine("Średnia ilość złota na turę: " + sredniaZlota);

            Console.WriteLine("Liczba tur z co najmniej 10 sztukami złota: " + turyZDuzaIloscia);
            Console.WriteLine("\nWyniki w odwrotnej kolejności (pętla for):");
            for (int i = zlotoWTurach.Length - 1; i >= 0; i--)
            {
                Console.WriteLine("Tura " + (i + 1) + ": " + zlotoWTurach[i] + " szt. złota");
            }
        }
    }
}
