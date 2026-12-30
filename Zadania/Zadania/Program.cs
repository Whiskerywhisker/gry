using System;

class Osoba
{
    public string imie;
    public int wiek;

    public Osoba(string imie, int wiek)
    {
        this.imie = imie;
        this.wiek = wiek;
    }
}

class Produkt
{
    public string nazwa;
    public double cena;
    public int ilosc;

    public Produkt(string nazwa, double cena, int ilosc)
    {
        this.nazwa = nazwa;
        this.cena = cena;
        this.ilosc = ilosc;
    }
}

class Gracz
{
    public string imie;
    public int wiek;
    public bool maKonto;

    public Gracz(string imie, int wiek, bool maKonto)
    {
        this.imie = imie;
        this.wiek = wiek;
        this.maKonto = maKonto;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Prosze podać opcje:");
        string opcja = Console.ReadLine();

        if (opcja == "1")
        {
            Zadanie1();
        }
        else if (opcja == "2")
        {
            Zadanie2();
        }
        else if (opcja == "5")
        {
            Zadanie5();
        }
        else if (opcja == "6")
        {
            Zadanie6();
        }
        else if (opcja == "8")
        {
            Zadanie8();
        }
        else if (opcja == "9")
        {
            Zadanie9();
        }
        else
        {
            Console.WriteLine("Opcja nieznana");
        }

        Console.WriteLine("Koniec programu");
        Console.ReadLine();
    }





    static void Zadanie1()
    {
        string imie = "Jan";
        int wiek = 17;

        Console.WriteLine($"Mam na imię {imie} i mam {wiek} lat.");
    }





    static void Zadanie2()
    {
        Osoba osoba1 = new Osoba("Jan", 17);
        Osoba osoba2 = new Osoba("Kasia", 20);

        Console.WriteLine($"{osoba1.imie}, {osoba1.wiek} lat");
        Console.WriteLine($"{osoba2.imie}, {osoba2.wiek} lat");
    }





    static void Zadanie5()
    {
        Produkt produkt1 = new Produkt("Chleb", 5, 3);

        double koszt = produkt1.cena * produkt1.ilosc;

        Console.WriteLine($"Produkt: {produkt1.nazwa}");
        Console.WriteLine($"Cena: {produkt1.cena} zł");
        Console.WriteLine($"Ilość: {produkt1.ilosc}");
        Console.WriteLine($"Koszt: {koszt} zł");
    }





    static void Zadanie6()
    {
        Gracz gracz1 = new Gracz("Jan", 18, true);
        Gracz gracz2 = new Gracz("Ela", 15, false);

        if (gracz1.wiek >= 16 && gracz1.maKonto)
        {
            Console.WriteLine($"{gracz1.imie} może grać.");
        }
        else
        {
            Console.WriteLine($"{gracz1.imie} nie może grać.");
        }

        if (gracz2.wiek >= 16 && gracz2.maKonto)
        {
            Console.WriteLine($"{gracz2.imie} może grać.");
        }
        else
        {
            Console.WriteLine($"{gracz2.imie} nie może grać.");
        }
    }




    static void Zadanie8()
    {
        Console.WriteLine("Podaj liczbę całkowitą:");
        int liczba = Convert.ToInt32(Console.ReadLine());

        if (liczba % 2 == 0)
        {
            Console.WriteLine("Liczba jest parzysta");
        }
        else
        {
            Console.WriteLine("Liczba jest nieparzysta");
        }
    }


    static void Zadanie9()
    {
        Console.WriteLine("Podaj liczbę punktów:");
        int punkty = Convert.ToInt32(Console.ReadLine());

        if (punkty < 0 || punkty > 100)
        {
            Console.WriteLine("Nieprawidłowa liczba punktów");
        }
        else if (punkty >= 90)
        {
            Console.WriteLine("Ocena: bardzo dobra");
        }
        else if (punkty >= 75)
        {
            Console.WriteLine("Ocena: dobra");
        }
        else if (punkty >= 50)
        {
            Console.WriteLine("Ocena: dostateczna");
        }
        else
        {
            Console.WriteLine("Ocena: niedostateczna");
        }
    }
}