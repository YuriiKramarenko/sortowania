
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== MENU =====");
        Console.WriteLine("1 - Punkty");
        Console.WriteLine("2 - Wybory");
        Console.WriteLine("3 - Najczęstszy rok");
        Console.WriteLine("4 - Muzea");

        int wybor = int.Parse(Console.ReadLine());

        switch (wybor)
        {
            case 1:
                ZadaniePunkty();
                break;

            case 2:
                ZadanieWybory();
                break;

            case 3:
                ZadanieLata();
                break;

            case 4:
                ZadanieMuzea();
                break;

            default:
                Console.WriteLine("Niepoprawny wybór");
                break;
        }
    }

    // =======================
    // 1. PUNKTY
    // =======================
    static void ZadaniePunkty()
    {
        List<double> wyniki = new List<double>();

        Console.WriteLine("SORTOWANIE: automatyczne sortowanie listy (szybkie sortowanie optymalizowane przez C#)");

        Console.WriteLine("Ile punktów?");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Podaj punkt {i + 1} (x y):");

            string[] dane = Console.ReadLine()
                .Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            int x = int.Parse(dane[0]);
            int y = int.Parse(dane[1]);

            double d = Math.Sqrt(x * x + y * y);
            wyniki.Add(Math.Round(d, 2));
        }

        wyniki.Sort();

        Console.WriteLine("\nWyniki (od najmniejszej odległości):");
        foreach (var w in wyniki)
            Console.WriteLine(w.ToString("F2"));
    }

    // =======================
    // 2. WYBORY
    // =======================
    static bool CzyPierwsza(int n)
    {
        if (n < 2) return false;

        for (int i = 2; i * i <= n; i++)
            if (n % i == 0)
                return false;

        return true;
    }

    static void ZadanieWybory()
    {
        List<int> pierwsze = new List<int>();

        Console.WriteLine("SORTOWANIE: automatyczne sortowanie liczb rosnąco");

        Console.WriteLine("Ile liczb?");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Podaj liczbe {i + 1}:");
            int liczba = int.Parse(Console.ReadLine());

            if (CzyPierwsza(liczba))
                pierwsze.Add(liczba);
        }

        pierwsze.Sort();

        Console.WriteLine("\nLiczby pierwsze (posortowane):");
        foreach (var p in pierwsze)
            Console.WriteLine(p);
    }

    // =======================
    // 3. LATA
    // =======================
    static void QuickSort(int[] tab, int left, int right)
    {
        int i = left;
        int j = right;
        int pivot = tab[(left + right) / 2];

        while (i <= j)
        {
            while (tab[i] < pivot) i++;
            while (tab[j] > pivot) j--;

            if (i <= j)
            {
                int temp = tab[i];
                tab[i] = tab[j];
                tab[j] = temp;

                i++;
                j--;
            }
        }

        if (left < j)
            QuickSort(tab, left, j);

        if (i < right)
            QuickSort(tab, i, right);
    }

    static void ZadanieLata()
    {
        Console.WriteLine("SORTOWANIE: ręcznie napisane sortowanie (QuickSort - szybkie dzielenie na mniejsze i większe)");

        Console.WriteLine("Ile lat?");
        int n = int.Parse(Console.ReadLine());

        int[] lata = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Rok {i + 1}:");
            lata[i] = int.Parse(Console.ReadLine());
        }

        QuickSort(lata, 0, lata.Length - 1);

        int najlepszyRok = lata[0];
        int max = 1;
        int licznik = 1;

        for (int i = 1; i < lata.Length; i++)
        {
            if


(lata[i] == lata[i - 1])
            {
                licznik++;
            }
            else
            {
                if (licznik > max)
                {
                    max = licznik;
                    najlepszyRok = lata[i - 1];
                }
                licznik = 1;
            }
        }

        if (licznik > max)
        {
            max = licznik;
            najlepszyRok = lata[lata.Length - 1];
        }

        Console.WriteLine($"\nNajczęstszy rok: {najlepszyRok}");
        Console.WriteLine($"Ilość wystąpień: {max}");
    }

    // =======================
    // 4. MUZEA
    // =======================
    static void ZadanieMuzea()
    {
        Console.WriteLine("SORTOWANIE: sortowanie według pierwszych cyfr (tysiące), malejąco");

        Console.WriteLine("Ile danych?");
        int n = int.Parse(Console.ReadLine());

        int[] dane = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Podaj liczbe {i + 1}:");
            dane[i] = int.Parse(Console.ReadLine());
        }

        Array.Sort(dane, (a, b) =>
            (b / 1000).CompareTo(a / 1000));

        Console.WriteLine("\nWyniki:");
        foreach (var d in dane)
            Console.WriteLine(d);
    }
}
