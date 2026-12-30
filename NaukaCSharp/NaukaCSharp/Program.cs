class Program
{
    static void Main()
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






// C# - język programownia (podobnie jak JavaScript)
// .NET - platforma do uruchamiania aplikacji napisanych w C#; framework (podobnie jak Vue.js)

// język        |   C#              | JavaScript
// framework    |   .NET            | Vue.js
// wykonywanie  |   kompilowany     | interpretowany
// typowanie    |   statyczne       | dynamiczne




// interpretowany - kod jest wykonywany w locie, w momencie uruchomienia programu (np. JavaScript)
// kod źródłowy -> interpreter -> wykonanie

// kompilowany - kod jest tłumaczony na kod maszynowy przed uruchomieniem programu (np. C#)
// kod źródłowy -> kompilator -> exe -> wykonanie

