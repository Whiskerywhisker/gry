let pytania = [
  {
    tresc: "2 + 2?",
    odpowiedz: "4",
  },
  {
    tresc: "Jaki kolor ma słońce?",
    odpowiedz: "żółty",
  },
  {
    tresc: "Jaką częścią mowy jest słowo 'kot'?",
    odpowiedz: "rzeczownik",
  },
  {
    tresc: "Mysz po angielsku",
    odpowiedz: "mouse",
  },
  {
    tresc: "9 x 9?",
    odpowiedz: "81",
  },
];

let numerPytania = Math.floor(Math.random() * pytania.length);
let liczbaPunktow = 0;

let trescPytania = document.getElementById("tresc-pytania");
let iloscPunktow = document.getElementById("punkty");
let input = document.getElementById("pole-z-odpowiedzia");
let komunikat = document.getElementById("komunikat");
let przycisk = document.getElementById("przycisk");
let numer = document.getElementById("numer-pytania");
let wynik = document.getElementById("wynik-koncowy");

function wyswietlPytanie() {
  let pytanie = pytania[numerPytania];

  trescPytania.innerText = pytanie.tresc;
  iloscPunktow.innerText = "Punkty: " + liczbaPunktow;
  numer.innerText = "Pytanie: " + (numerPytania + 1);
}

function sprawdzOdpowiedz() {
  let pytanie = pytania[numerPytania];

  if (input.value.trim().toLowerCase() === pytanie.odpowiedz.toLowerCase()) {
    liczbaPunktow++;
    komunikat.innerText = "Poprawna odpowiedź!";
  } else {
    komunikat.innerText = "Błędna odpowiedź!";
  }

  iloscPunktow.innerText = "Punkty: " + liczbaPunktow;

  numerPytania++;
  input.value = "";

  if (numerPytania < pytania.length) {
    wyswietlPytanie();
  } else {
    trescPytania.innerText = "Koniec quizu!";
    numer.innerText = "Wszystkie pytania rozwiązane.";
    wynik.innerText = "Twój wynik: " + liczbaPunktow + " / " + pytania.length;
    przycisk.disabled = true;
    input.disabled = true;
  }
}

function nowaGra() {
  numerPytania = Math.floor(Math.random() * pytania.length);
  liczbaPunktow = 0;

  przycisk.disabled = false;
  input.disabled = false;

  input.value = "";
  komunikat.innerText = "---";
  wynik.innerText = "";

  wyswietlPytanie();
}

// Start programu
wyswietlPytanie();
