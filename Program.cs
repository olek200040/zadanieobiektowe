///Zadanie 1 

///Napisz program wczytujący z klawiatury liczbę całkowitą. Program powinien przyjmować jedynie liczbę dodatnią. Jeśli użytkownik poda liczbę ujemną, to powinien zostać poinformowany, że wymagana jest liczba dodatnia i poproszony o kolejną liczbę. Próbę wczytywania liczby powtarzamy dopóty, dopóki użytkownik nie poda liczby poprawnej (dodatniej). Taki sposób zapewnienia poprawności wczytywanych danych nazywać będziemy pętlą zaporową. 
using System;

internal class Program

{

    private static void Main(string[] args)

    {
        Console.WriteLine("Wpisz liczbe");
        int x;
        x = int.Parse(Console.ReadLine());
        while (x < 0)
        {
            Console.WriteLine("Wpisz liczbe dodatnią ");
            x = int.Parse(Console.ReadLine());
        }
        if (x > 0)
        {
            Console.WriteLine("Wpisałeś dodatnią liczbe");
        }

        //zadanie 2 
        //Wykorzystując pętlę zaporową napisz program, wyznaczający pole dowolnej figury. Program jako dane(długości boków figury) powinien przyjmować wyłącznie liczby dodatnie.
        {
            double a, b;

            do
            {
                Console.Write("Wpisz długość boku a ");
                a = Convert.ToDouble(Console.ReadLine());
            } while (a <= 0);

            do
            {
                Console.Write("Wpisz długość boku b  ");
                b = Convert.ToDouble(Console.ReadLine());
            } while (b <= 0);
            double pole = a * b;
            Console.WriteLine($"Pole prostokąta wynosi: {pole}");
        }
        //zadanie 3
        //Wykorzystując pętlę zaporową napisz program, wyznaczający objętość dowolnej bryły. Program jako dane(długości boków bryły) powinien przyjmować wyłącznie liczby dodatnie.
        {
            double a, b, h;
            do
            {
                Console.Write("Podaj długość a ");
                a = Convert.ToDouble(Console.ReadLine());
            } while (a <= 0);
            do
            {
                Console.Write("Podaj długość b ");
                b = Convert.ToDouble(Console.ReadLine());
            } while (b <= 0);
            do
            {
                Console.Write("Podaj wysokość h  ");
                h = Convert.ToDouble(Console.ReadLine());
            } while (h <= 0);
            double objetosc = a * b * h;
            Console.WriteLine($"Objętość prostopadłościanu wynosi {objetosc}");
        }
        //zadanie 4
        //Napisz program wyznaczający sumę n początkowych liczb parzystych. Liczbę n należy pobrać od użytkownika. 
        {
            int n;
            do
            {
                Console.Write("Podaj liczbę n ");
                n = Convert.ToInt32(Console.ReadLine());
            } while (n <= 0);
            int suma = 0;
            int liczba = 2;
            for (int i = 1; i <= n; i++)
            {
                suma += liczba;
                liczba += 2;
            }
            Console.WriteLine($"Suma {n} początkowych liczb parzystych wynosi: {suma}");
        }
        //zadanie 8
        //Napisz program wyznaczający sumę cyfr liczby n.Liczbę n należy pobrać od użytkownika. 
        {
            Console.WriteLine("Podaj liczbę n:");
            int r = int.Parse(Console.ReadLine());
            int suma4 = 0;
            while (r > 0)
            {
                int cyfra = r % 10;
                suma4 += cyfra;
                r /= 10;
            }
            Console.WriteLine("Suma cyfr wynosi: " + suma4);
            //Zadanie 5
            //Napisz program wyznaczający sumę n początkowych liczb nieparzystych. Liczbę n należy pobrać od użytkownika. 

            Console.WriteLine("Podaj n:");
            int m = int.Parse(Console.ReadLine());
            int suma1 = 0;

            for (int i = 0; i < m; i++)
            {
                suma1 += (2 * i + 1);
            }

            Console.WriteLine("Suma wynosi: " + suma1);
        }
        //Zadanie 9
        //Napisz program wyznaczający wartość n! zadanej liczby n. Liczbę n należy pobrać od użytkownika. 
        Console.WriteLine("Podaj liczbę n:");
        int p = int.Parse(Console.ReadLine());
        long sila = 1;
        for (int i = 1; i <= p; i++)
        {
            sila *= i;
        }
        //Zadanie 7
        //Napisz program wyznaczający sumę n początkowych liczb kończących się cyfrą 1, 2 lub 7. Liczbę n należy pobrać od użytkownika. 
        Console.WriteLine("Podaj n:");
        int o = int.Parse(Console.ReadLine());
        int suma9 = 0;
        int liczba1 = 1;
        for (int i = 0; i < o;)
        {
            int ostatniaCyfra = liczba1 % 10; if (ostatniaCyfra == 1 || ostatniaCyfra == 2 || ostatniaCyfra == 7)
            {
                suma9 += liczba1;
                i++;
            }
            liczba1++;
        }
        Console.WriteLine("suma wynosi" + suma9);
    }
}

