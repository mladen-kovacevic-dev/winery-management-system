using System;
using System.Text;
using Domain.Enumeracije;
using Domain.Modeli;

namespace Presentation.PomocneMetode
{
    public static class AutentifikacijaPomocna
    {
        public static string ProcitajLozinkuSaMaskiranjem()
        {
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Remove(sb.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (char.IsControl(key.KeyChar))
                    continue;
                sb.Append(key.KeyChar);
                Console.Write("*");
            }
            return sb.ToString();
        }
        public static string NormalizujKorisnickoIme(string korisnickoIme)
        {
            string s = (korisnickoIme ?? "").Trim();
            return s.ToLower();
        }
        public static bool ValidanUnosZaPrijavu(string korisnickoIme, string lozinka)
        {
            return !string.IsNullOrWhiteSpace(korisnickoIme) && !string.IsNullOrWhiteSpace(lozinka);
        }
        public static bool ValidanUnosZaRegistraciju(string korisnickoIme, string lozinka, string imePrezime)
        {
            return !string.IsNullOrWhiteSpace(korisnickoIme) && !string.IsNullOrWhiteSpace(lozinka) && !string.IsNullOrWhiteSpace(imePrezime);
        }
        public static Korisnik KreirajKorisnikaZaRegistraciju(string korisnickoIme, string lozinka, string imePrezime, TipKorisnika uloga)
        {
            return new Korisnik(NormalizujKorisnickoIme(korisnickoIme), lozinka.Trim(), imePrezime.Trim(), uloga);
        }
        public static void PrikaziMWRNaslov()
        {
            Console.Clear();
            int sirina = Console.WindowWidth;
            if (sirina < 60) sirina = 60;
            sirina = sirina - 1;
            string linija = new string('=', sirina);
            string[] logo ={
                             @"███╗   ███╗ ██████╗ ██╗    ██╗",
                             @"████╗ ████║ ██╔══██╗██║    ██║",
                             @"██╔████╔██║ ██████╔╝██║ █╗ ██║",
                             @"██║╚██╔╝██║ ██╔══██╗██║███╗██║",
                             @"██║ ╚═╝ ██║ ██║  ██║╚███╔███╔╝",
                             @"╚═╝     ╚═╝ ╚═╝  ╚═╝ ╚══╝╚══╝"
                           };
            
            string subtitle = "Monte Rosso Winery - Welcome!";
            
            linija = new string('=', sirina);
            
            Console.WriteLine(linija);
            foreach (string red in logo)
            {
                int pad = (sirina - red.Length) / 2;
                if (pad < 0) pad = 0;
                Console.WriteLine(new string(' ', pad) + red);
            }
            Console.WriteLine(linija);
            int padSub = (sirina - subtitle.Length) / 2;
            if (padSub < 0) padSub = 0;
            Console.WriteLine(new string(' ', padSub) + subtitle);
            Console.WriteLine(linija);
            Console.WriteLine();
        }
        public static void PrikaziOpcije()
        {
            Console.WriteLine("1. Prijava");
            Console.WriteLine("2. Registracija");
            Console.WriteLine("0. Izlaz");
            Console.WriteLine();
            Console.Write("Izaberite opciju: ");
        }
        public static void PrikaziGreskuPrijave()
        {
            Console.WriteLine();
            Console.WriteLine("Pogrešno korisničko ime ili lozinka.");
            Console.WriteLine("Pritisnite bilo koji taster za povratak...");
            Console.ReadKey(true);
        }
        public static void PrikaziNeispravanIzbor()
        {
            Console.WriteLine();
            Console.WriteLine("Neispravan izbor.");
            Console.WriteLine("Pritisnite bilo koji taster...");
            Console.ReadKey(true);
        }

        public static void PrikaziRezultatRegistracije(bool uspesno)
        {
            Console.WriteLine();
            if (uspesno) Console.WriteLine("Registracija uspešna! Možete se prijaviti.");
            else Console.WriteLine("Registracija nije uspela (korisničko ime zauzeto ili nevalidan unos).");
            Console.WriteLine("Pritisnite bilo koji taster za nastavak...");
            Console.ReadKey(true);
        }
        public static TipKorisnika IzaberiUlogu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Izaberite ulogu:");
                Console.WriteLine("1. Kelar majstor");
                Console.WriteLine("2. Glavni enolog");
                Console.Write("Izbor: ");
                string izbor = (Console.ReadLine() ?? "").Trim();
                if (izbor == "1") return TipKorisnika.KelarMajstor;
                if (izbor == "2") return TipKorisnika.GlavniEnolog;
                Console.WriteLine("Neispravan izbor, pokušajte ponovo.");
            }
        }
        public static void PrikaziNaslovPunomSirnom(string naslov)
        {
            Console.Clear();
            int sirina = Console.WindowWidth;
            if (sirina < 20) sirina = 20;
            string linija = new string('=', sirina);
            Console.WriteLine(linija);
            Console.WriteLine();
            int padding = (sirina - naslov.Length) / 2;
            if (padding < 0) padding = 0;
            Console.WriteLine(new string(' ', padding) + naslov);
            Console.WriteLine();
            Console.WriteLine(linija);
            Console.WriteLine();
        }
        public static void PrikaziGreskuNepoklapanjaLozinki()
        {
            Console.WriteLine();
            Console.WriteLine("Lozinke se ne poklapaju.");
            Console.WriteLine("Pritisnite bilo koji taster da pokušate ponovo...");
            Console.ReadKey(true);
        }

    }
}
