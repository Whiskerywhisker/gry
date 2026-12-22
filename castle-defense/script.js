Vue.createApp({
  data() {
    return {
      ataki: ["Ogień 🔥", "Woda 💧", "Liść 🌿"],
      typy: ["ogień", "woda", "liść"],
      pokonuje: {
        ogień: "liść",
        woda: "ogień",
        liść: "woda",
      },
      runda: 1,
      komunikat: "Potwór się zbliża!",
      koniec: false,
    };
  },

  methods: {
    zagraj(atak) {
      const typAtaku = this.typy[this.ataki.indexOf(atak)];
      const potwor = this.typy[Math.floor(Math.random() * this.typy.length)];

      let wynik;

      if (typAtaku === potwor) {
        wynik = "Remis!";
      } else if (this.pokonuje[typAtaku] === potwor) {
        wynik = "Wygrana! Zamek obroniony.";
      } else {
        wynik = "Przegrana! Potwór zaatakował zamek.";
      }

      this.komunikat = `Twój atak: ${typAtaku}. Potwór: ${potwor}. ${wynik}`;

      if (this.runda === 5) {
        this.koniec = true;
        this.komunikat += " Koniec gry!";
      } else {
        this.runda++;
      }
    },

    restart() {
      this.runda = 1;
      this.komunikat = "Potwór się zbliża!";
      this.koniec = false;
    },
  },
}).mount("#app");
