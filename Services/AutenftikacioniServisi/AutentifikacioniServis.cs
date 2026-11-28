using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.AutenftikacioniServisi
{
    public class AutentifikacioniServis : IAutentifikacijaServis
    {
        private readonly IKorisniciRepozitorijum korisniciRepozitorijum;
        private readonly ILoggerServis logger;

        public AutentifikacioniServis(IKorisniciRepozitorijum korisniciRepo, ILoggerServis loggerServis)
        {
            korisniciRepozitorijum = korisniciRepo;
            logger = loggerServis;
        }

        public (bool, Korisnik) Prijava(string korisnickoIme, string lozinka)
        {
            try
            {
                logger.Info("Pokusaj prijave korisnika: " + (korisnickoIme ?? ""));

                if (string.IsNullOrWhiteSpace(korisnickoIme) || string.IsNullOrWhiteSpace(lozinka))
                {
                    logger.Warning("Prijava neuspesna - prazno korisnicko ime ili lozinka.");
                    return (false, new Korisnik());
                }

                Korisnik korisnik = korisniciRepozitorijum.PronadjiKorisnikaPoKorisnickomImenu(korisnickoIme);

                if (korisnik == null || string.IsNullOrWhiteSpace(korisnik.KorisnickoIme))
                {
                    logger.Warning("Prijava neuspesna - korisnik nije pronadjen: " + korisnickoIme);
                    return (false, new Korisnik());
                }

                if (korisnik.Lozinka != lozinka)
                {
                    logger.Warning("Prijava neuspesna - pogresna lozinka za korisnika: " + korisnickoIme);
                    return (false, new Korisnik());
                }

                logger.Info("Prijava uspesna za korisnika: " + korisnickoIme);
                return (true, korisnik);
            }
            catch
            {
                logger.Error("Greska tokom prijave korisnika: " + (korisnickoIme ?? ""));
                return (false, new Korisnik());
            }
        }

        public (bool, Korisnik) Registracija(Korisnik noviKorisnik)
        {
            try
            {
                string username = noviKorisnik?.KorisnickoIme ?? "";
                logger.Info("Pokusaj registracije korisnika: " + username);

                if (noviKorisnik == null || string.IsNullOrWhiteSpace(noviKorisnik.KorisnickoIme) || string.IsNullOrWhiteSpace(noviKorisnik.Lozinka))
                {
                    logger.Warning("Registracija neuspesna - prazno korisnicko ime ili lozinka.");
                    return (false, new Korisnik());
                }

                Korisnik postoji = korisniciRepozitorijum.PronadjiKorisnikaPoKorisnickomImenu(noviKorisnik.KorisnickoIme);

                if (postoji != null && !string.IsNullOrWhiteSpace(postoji.KorisnickoIme))
                {
                    logger.Warning("Registracija neuspesna - korisnicko ime vec postoji: " + noviKorisnik.KorisnickoIme);
                    return (false, new Korisnik());
                }

                Korisnik dodat = korisniciRepozitorijum.DodajKorisnika(noviKorisnik);

                if (dodat == null || string.IsNullOrWhiteSpace(dodat.KorisnickoIme))
                {
                    logger.Error("Registracija neuspesna - dodavanje korisnika nije uspelo: " + noviKorisnik.KorisnickoIme);
                    return (false, new Korisnik());
                }

                logger.Info("Registracija uspesna za korisnika: " + noviKorisnik.KorisnickoIme);
                return (true, dodat);
            }
            catch
            {
                logger.Error("Greska tokom registracije korisnika: " + (noviKorisnik?.KorisnickoIme ?? ""));
                return (false, new Korisnik());
            }
        }

    }
}
