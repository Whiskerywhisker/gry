class KlasaSto
{
    public static void Uruchom()
    {
        Console.WriteLine("Wpisz liczbę, a program wyświetli liczbę większą o 100: ");

        string input = Console.ReadLine();

        int input_jako_liczba = int.Parse(input);

        int sto = 100;
        int wynik = input_jako_liczba + sto;

        Console.WriteLine($"Wynik: {wynik}");
        Console.WriteLine("Koniec programu.");
        Console.ReadLine();
    }
}
