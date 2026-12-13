//lab3
//1
Console.Write("while: ");
        int i = 1;
        while (i <= 10)
        {
            Console.Write(i + " ");
            i++;
        }
        Console.WriteLine();

        Console.Write("do-while: ");
        int j = 1;
        do
        {
            Console.Write(j + " ");
            j++;
        } while (j <= 10);
        Console.WriteLine();

        Console.Write("Rosnąco: ");
        for (int k = 1; k <= 10; k++)
        {
            Console.Write(k + " ");
        }
        Console.WriteLine();

        Console.Write("Malejąco: ");
        for (int k = 10; k >= 1; k--)
        {
            Console.Write(k + " ");
        }
        Console.WriteLine();

        Console.Write("Parzyste: ");
        for (int k = 0; k <= 20; k += 2)
        {
            Console.Write(k + " ");
        }
        Console.WriteLine();

        Console.WriteLine("Start!");
//2
        {
        Console.Write("Ile dni trwa wyprawa? ");
        int dni = int.Parse(Console.ReadLine());

        int sumaZlota = 0;
        int udaneDni = 0;

        for (int dzien = 1; dzien <= dni; dzien++)
        {
            Console.Write($"Złoto w dniu {dzien}: ");
            int zloto = int.Parse(Console.ReadLine());

            sumaZlota += zloto;

            if (zloto > 10)
            {
                udaneDni++;
            }
        }

        Console.WriteLine($"Łącznie znaleziono: {sumaZlota} sztuk złota.");
        Console.WriteLine($"Dni z wynikiem powyżej 10: {udaneDni}.");
    }
//3
Console.Write("Podaj wysokość choinki (2-10): ");
        int wysokosc = int.Parse(Console.ReadLine());

        for (int wiersz = 1; wiersz <= wysokosc; wiersz++)
        {
            for (int spacja = 1; spacja <= wysokosc - wiersz; spacja++)
            {
                Console.Write(" ");
            }

            for (int gwiazdka = 1; gwiazdka <= 2 * wiersz - 1; gwiazdka++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        for (int spacja = 1; spacja <= wysokosc - 1; spacja++)
        {
            Console.Write(" ");
        }
        Console.WriteLine("*");
//4
int liczbaTur = 0;

        while (true)
        {
            Console.Write("Podaj liczbę tur: ");
            string wejscie = Console.ReadLine();

            if (!int.TryParse(wejscie, out liczbaTur))
            {
                Console.WriteLine("Wpisz liczbę całkowitą.");
                continue;
            }

            if (liczbaTur < 1)
            {
                Console.WriteLine("Liczba nie może być mniejsza niż 1.");
                continue;
            }

            if (liczbaTur > 10)
            {
                Console.WriteLine("Liczba musi należeć do zakresu 1–10.");
                continue;
            }

            break;
        }

        Console.WriteLine($"Rozpoczynam grę na {liczbaTur} tur.");

        for (int tura = 1; tura <= liczbaTur; tura++)
        {
            Console.WriteLine($"Tura {tura} z {liczbaTur}");
        }  
