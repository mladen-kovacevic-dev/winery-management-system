using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using Presentation.PomocneMetode;
using System;

namespace Presentation.Authentifikacija
{
    public class AutentifikacioniMeni
    {
        private readonly IAutentifikacijaServis autentifikacijaServis;

        public AutentifikacioniMeni(IAutentifikacijaServis autentifikacijaServis)
        {
            this.autentifikacijaServis = autentifikacijaServis;
        }
        public (bool uspesno, Korisnik korisnik) Pokreni()
        {
            Korisnik korisnik = new Korisnik();

            try
            {
                while (true)
                {
                    AutentifikacijaPomocna.PrikaziMWRNaslov();
                    AutentifikacijaPomocna.PrikaziOpcije();

                    string izbor = (Console.ReadLine() ?? "").Trim();

                    if (izbor == "1")
                    {
                        bool ok = TryLogin(out Korisnik ulogovan);
                        if (ok)
                            korisnik = ulogovan;

                        return (ok, korisnik);
                    }

                    if (izbor == "2")
                    {
                        TryRegister();
                        continue;
                    }

                    if (izbor == "0")
                    {
                        return (false, new Korisnik());
                    }

                    AutentifikacijaPomocna.PrikaziNeispravanIzbor();
                }
            }
            catch
            {
                return (false, new Korisnik());
            }
        }


        private bool TryLogin(out Korisnik korisnik)
        {
            korisnik = new Korisnik();
            try
            {
                AutentifikacijaPomocna.PrikaziMWRNaslov();
                Console.WriteLine("PRIJAVA KORISNIKA");
                Console.WriteLine("-----------------");
                Console.WriteLine();
                Console.Write("Korisničko ime: ");
                string korisnickoIme = (Console.ReadLine() ?? "").Trim();
                Console.Write("Lozinka: ");
                string lozinka = AutentifikacijaPomocna.ProcitajLozinkuSaMaskiranjem().Trim();
                if (!AutentifikacijaPomocna.ValidanUnosZaPrijavu(korisnickoIme, lozinka))
                {
                    AutentifikacijaPomocna.PrikaziGreskuPrijave();
                    return false;
                }
                string normalizovano = AutentifikacijaPomocna.NormalizujKorisnickoIme(korisnickoIme);
                (bool uspesno, Korisnik prijavljen) = autentifikacijaServis.Prijava(normalizovano, lozinka);
                if (!uspesno)
                {
                    AutentifikacijaPomocna.PrikaziGreskuPrijave();
                    return false;
                }
                korisnik = prijavljen;
                return true;
            }
            catch
            {
                korisnik = new Korisnik();
                return false;
            }
        }
        private void TryRegister()
        {
            try
            {
                Console.Clear();

                AutentifikacijaPomocna.PrikaziMWRNaslov();
                Console.WriteLine("REGISTRACIJA NOVOG KORISNIKA");
                Console.WriteLine("----------------------------------");
                Console.Write("Korisničko ime: ");
                string korisnickoIme = (Console.ReadLine() ?? "").Trim();
                Console.Write("Lozinka: ");
                string lozinka = AutentifikacijaPomocna.ProcitajLozinkuSaMaskiranjem().Trim();
                Console.Write("Potvrdi lozinku: ");
                string potvrdaLozinke = AutentifikacijaPomocna.ProcitajLozinkuSaMaskiranjem().Trim();
                if (lozinka != potvrdaLozinke)
                {
                    AutentifikacijaPomocna.PrikaziGreskuNepoklapanjaLozinki();
                    return;
                }
                Console.Write("Ime i prezime: ");
                string imePrezime = (Console.ReadLine() ?? "").Trim();
                if (!AutentifikacijaPomocna.ValidanUnosZaRegistraciju(korisnickoIme, lozinka, imePrezime))
                {
                    AutentifikacijaPomocna.PrikaziRezultatRegistracije(false);
                    return;
                }
                TipKorisnika uloga = AutentifikacijaPomocna.IzaberiUlogu();
                Korisnik novi = AutentifikacijaPomocna.KreirajKorisnikaZaRegistraciju(korisnickoIme, lozinka, imePrezime, uloga);
                (bool uspesno, _) = autentifikacijaServis.Registracija(novi);
                AutentifikacijaPomocna.PrikaziRezultatRegistracije(uspesno);
            }
            catch
            {
                AutentifikacijaPomocna.PrikaziRezultatRegistracije(false);
            }
        }
    }
}
