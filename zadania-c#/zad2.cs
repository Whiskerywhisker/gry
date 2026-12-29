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

class Program
{
    static void Main(string[] args)
    {
        Osoba osoba1 = new Osoba("Jan", 17);
        Osoba osoba2 = new Osoba("Kasia", 20);

        Console.WriteLine("{osoba1.imie}, {osoba1.wiek} lat");
        Console.WriteLine("{osoba2.imie}, {osoba2.wiek} lat");
    }
}