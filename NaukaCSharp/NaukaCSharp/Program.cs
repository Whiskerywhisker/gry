// Co to funkcja?
// Funkcja to blok kodu, który wykonuje określone zadanie i może zwracać wartość.

// Co to metoda?
// Metoda to funkcja, która jest zdefiniowana w klasie.

using NaukaCSharp;

class Program
{
    static void Main()
    {
        string wybor = Początek();

        if (wybor == "sto")
        {
            KlasaSto.Uruchom();
        }
        else
        {
            KlasaNieznana.Uruchom();
        }

        Koniec();
    }

    static string Początek()
    {
        Console.WriteLine("Napisz komendę:");
        string wybor = Console.ReadLine();

        if (wybor == "100")
        {
            wybor = "sto";
        }

        return wybor;
    }

    static void Koniec()
    {
        Console.WriteLine("Wciśnij enter, aby zakończyć program.");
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

