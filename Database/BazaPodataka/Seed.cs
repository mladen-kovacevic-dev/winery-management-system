using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Database.BazaPodataka
{
    public static class SeedPodaci
    {
        private static readonly Guid VinskiPodrumPodrumId = new Guid("11111111-2222-3333-4444-999999911249");
        private static readonly Guid LokalniKelarId = new Guid("11111111-2222-3333-4444-999992502999");

        public static void UbaciInicijalnePodatke(IKorisniciRepozitorijum korisniciRepo, IVinoveLozeRepozitorijum vinoveLozeRepo, IVinaRepozitorijum vinaRepo, IPaleteRepozitorijum paleteRepo, IFaktureRepozitorijum faktureRepo, IVinskiPodrumiRepozitorijum vinskiPodrumiRepo)
        {
            SeedKorisnikeAkoNema(korisniciRepo);
            SeedVinoveLozeAkoNema(vinoveLozeRepo);
            SeedVinaAkoNema(vinaRepo, vinoveLozeRepo);
            SeedPaleteAkoNema(paleteRepo, vinaRepo);
            SeedFaktureAkoNema(faktureRepo, vinaRepo);
            SeedVinskePodrumeAkoNema(vinskiPodrumiRepo);
        }
        private static void SeedVinskePodrumeAkoNema(IVinskiPodrumiRepozitorijum repo)
        {
            if (repo == null) return;
            if (repo.SviVinskiPodrumi().Any()) return;
            repo.DodajVinskiPodrum(
                new VinskiPodrum("Centralni vinski podrum", 12.0, 200)
                {
                    Id = VinskiPodrumPodrumId
                }
            );
        }
        private static void SeedKorisnikeAkoNema(IKorisniciRepozitorijum korisniciRepo)
        {
            if (korisniciRepo == null) return;
            if (korisniciRepo.SviKorisnici().Any()) return;
            // Public local-demo accounts only. Do not use real credentials in this XML-backed demo.
            korisniciRepo.DodajKorisnika(new Korisnik("enolog", "enolog123", "Glavni Enolog", TipKorisnika.GlavniEnolog));
            korisniciRepo.DodajKorisnika(new Korisnik("kelar", "kelar123", "Kelar Majstor", TipKorisnika.KelarMajstor));
        }
        private static void SeedVinoveLozeAkoNema(IVinoveLozeRepozitorijum vinoveLozeRepo)
        {
            if (vinoveLozeRepo == null) return;
            if (vinoveLozeRepo.SveVinoveLoze().Any()) return;
            List<VinovaLoza> loze = new List<VinovaLoza>
            {
                new VinovaLoza("Merlot",               22.5, 2018, "Backa", FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Merlot",               24.2, 2019, "Backa", FazaZrelosti.SpremnaZaBerbu),

                new VinovaLoza("Cabernet Sauvignon",   23.8, 2017, "Srem",  FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Cabernet Sauvignon",   21.9, 2016, "Srem",  FazaZrelosti.SpremnaZaBerbu),

                new VinovaLoza("Pinot Noir",           22.0, 2019, "Srem",  FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Pinot Noir",           23.1, 2020, "Srem",  FazaZrelosti.SpremnaZaBerbu),

                new VinovaLoza("Rose Provence",        20.5, 2020, "Backa", FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Rose Cabernet",        21.0, 2021, "Backa", FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Rose Muscat",          19.8, 2021, "Banat", FazaZrelosti.SpremnaZaBerbu),

                new VinovaLoza("Chardonnay",           19.6, 2020, "Banat", FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Chardonnay",           18.9, 2021, "Banat", FazaZrelosti.SpremnaZaBerbu),

                new VinovaLoza("Sauvignon Blanc",      20.2, 2021, "Backa", FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Sauvignon Blanc",      21.1, 2020, "Backa", FazaZrelosti.SpremnaZaBerbu),

                new VinovaLoza("Riesling",             18.7, 2021, "Banat", FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Riesling",             19.4, 2020, "Banat", FazaZrelosti.SpremnaZaBerbu),

                new VinovaLoza("Pinot Grigio",         19.9, 2021, "Srem",  FazaZrelosti.SpremnaZaBerbu),
                new VinovaLoza("Pinot Grigio",         20.6, 2020, "Srem",  FazaZrelosti.SpremnaZaBerbu),
            };

            for (int i = 0; i < loze.Count; i++)
                vinoveLozeRepo.DodajVinovuLozu(loze[i]);
        }
        private static void SeedVinaAkoNema(IVinaRepozitorijum vinaRepo, IVinoveLozeRepozitorijum vinoveLozeRepo)
        {
            if (vinaRepo == null || vinoveLozeRepo == null) return;
            if (vinaRepo.SvaVina().Any()) return;
            var ponuda = new List<(string Naziv, KategorijaVina Kat, int B075, int B15)>
            {
                ("Merlot",             KategorijaVina.KvalitetnoVino, 18, 9),
                ("Cabernet Sauvignon", KategorijaVina.PremiumVino,    12, 6),
                ("Pinot Noir",         KategorijaVina.PremiumVino,    10, 5),

                ("Rose Provence",      KategorijaVina.KvalitetnoVino, 14, 7),
                ("Rose Cabernet",      KategorijaVina.StolnoVino,     14, 7),
                ("Rose Muscat",        KategorijaVina.StolnoVino,     12, 6),

                ("Chardonnay",         KategorijaVina.KvalitetnoVino, 16, 8),
                ("Sauvignon Blanc",    KategorijaVina.PremiumVino,    12, 6),
                ("Riesling",           KategorijaVina.StolnoVino,     14, 7),
                ("Pinot Grigio",       KategorijaVina.KvalitetnoVino, 14, 7),
            };

            for (int i = 0; i < ponuda.Count; i++)
            {
                string naziv = ponuda[i].Naziv;
                KategorijaVina kat = ponuda[i].Kat;
                VinovaLoza loza = NadjiPrvuLozu(vinoveLozeRepo, naziv);
                if (loza.Id == Guid.Empty)
                    continue; 
                double zap075 = 0.75;
                double cena075 = CenaSaZapreminom(kat, zap075);
                DodajSerijuVina(vinaRepo, naziv, kat, zap075, loza.Id, ponuda[i].B075, cena075);
                double zap15 = 1.5;
                double cena15 = CenaSaZapreminom(kat, zap15);
                DodajSerijuVina(vinaRepo, naziv, kat, zap15, loza.Id, ponuda[i].B15, cena15);
            }
        }
        private static double BaznaCena(KategorijaVina kategorija)
        {
            if (kategorija == KategorijaVina.StolnoVino) return 450;
            if (kategorija == KategorijaVina.KvalitetnoVino) return 650;
            if (kategorija == KategorijaVina.PremiumVino) return 900;
            return 0;
        }
        private static double CenaSaZapreminom(KategorijaVina kategorija, double zapremina)
        {
            double baza = BaznaCena(kategorija);
            if (zapremina >= 1.5) return baza * 1.8;
            return baza;
        }
        private static void DodajSerijuVina(IVinaRepozitorijum vinaRepo, string nazivVina, KategorijaVina kategorija, double zapremina, Guid vinovaLozaId, int brojFlasa,double cena)
        {
            DateTime datum = DateTime.Now;
            for (int i = 0; i < brojFlasa; i++)
            {
                string sifra = nazivVina.ToUpper() + "-" + datum.Year + "-" + Guid.NewGuid().ToString("N").Substring(0, 8);
                Vino v = new Vino(nazivVina, kategorija, zapremina, sifra, vinovaLozaId, datum, cena);
                vinaRepo.DodajVino(v);
            }
        }

        private static VinovaLoza NadjiPrvuLozu(IVinoveLozeRepozitorijum repo, string naziv)
        {
            foreach (VinovaLoza l in repo.SveVinoveLoze())
                if (l != null && l.Naziv == naziv)
                    return l;
            return new VinovaLoza { Id = Guid.Empty };
        }

        private static void SeedPaleteAkoNema(IPaleteRepozitorijum paleteRepo, IVinaRepozitorijum vinaRepo)
        {
            if (paleteRepo == null || vinaRepo == null) return;
            if (paleteRepo.SvePalete().Any()) return;
            List<Vino> svaVina = vinaRepo.SvaVina().Where(v => v != null).ToList();
            if (svaVina.Count == 0) return;
            List<Guid> prvih6 = new List<Guid>();
            for (int i = 0; i < svaVina.Count && prvih6.Count < 6; i++)
                prvih6.Add(svaVina[i].Id);
            paleteRepo.DodajPaletu(new Paleta("PAL-001", "Novi Sad", VinskiPodrumPodrumId, prvih6, StatusPalete.Upakovana));
            paleteRepo.DodajPaletu(new Paleta("PAL-002", "Beograd", LokalniKelarId, UzmiIds(svaVina, 6, 6), StatusPalete.Otpremljena));
            paleteRepo.DodajPaletu(new Paleta("PAL-003", "Novi Sad", LokalniKelarId, UzmiIds(svaVina, 12, 6), StatusPalete.Otpremljena));
        }
        private static List<Guid> UzmiIds(List<Vino> svaVina, int startIndex, int count)
        {
            List<Guid> ids = new List<Guid>();
            for (int i = startIndex; i < svaVina.Count && ids.Count < count; i++)
                ids.Add(svaVina[i].Id);
            return ids;
        }
        private static void SeedFaktureAkoNema(IFaktureRepozitorijum faktureRepo, IVinaRepozitorijum vinaRepo)
        {
            if (faktureRepo == null || vinaRepo == null) return;
            if (faktureRepo.SveFakture().Any()) return;
            List<Vino> vina = vinaRepo.SvaVina().Where(v => v != null).ToList();
            if (vina.Count == 0) return;
            Dictionary<string, StavkaFakture> mapa = new Dictionary<string, StavkaFakture>();
            for (int i = 0; i < vina.Count && i < 8; i++)
            {
                Vino v = vina[i];
                string key = v.Naziv + "|" + v.Kategorija + "|" + v.Zapremina + "|" + v.Cena;
                if (!mapa.ContainsKey(key))
                    mapa[key] = new StavkaFakture(v.Naziv, v.Kategorija, v.Zapremina, 0, v.Cena);
                mapa[key].Kolicina = mapa[key].Kolicina + 1;
            }
            List<StavkaFakture> stavke = mapa.Values.ToList();
            double ukupan = 0;
            for (int i = 0; i < stavke.Count; i++)
                ukupan += stavke[i].Iznos;
            Faktura f = new Faktura
            {
                TipProdaje = TipProdaje.RestoranskaProdaja,
                NacinPlacanja = NacinPlacanja.Gotovina,
                Stavke = stavke,
                UkupanIznos = ukupan
            };

            faktureRepo.DodajFakturu(f);
        }
    }
}
