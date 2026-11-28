using System;
using System.Collections.Generic;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.PomocneMetode;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.VinogradarstvoServisi
{
    public class VinogradarstvoServis : IVinogradarstvoServis
    {
        private readonly IVinoveLozeRepozitorijum vinoveLozeRepo;
        private readonly ILoggerServis logger;
        public VinogradarstvoServis(IVinoveLozeRepozitorijum vinoveLozeRepozitorijum, ILoggerServis loggerServis)
        {
            vinoveLozeRepo = vinoveLozeRepozitorijum;
            logger = loggerServis;
        }
        public VinovaLoza PosadiNovuLozu(string naziv, int godinaSadnje, string regionUzgoja)
        {
            try
            {
                logger.Info("Vinogradarstvo: sadnja nove loze.");
                if (!VinogradarstvoPomocneMetode.ValidanNaziv(naziv) || !VinogradarstvoPomocneMetode.ValidanRegion(regionUzgoja) || !VinogradarstvoPomocneMetode.ValidnaGodina(godinaSadnje))
                {
                    logger.Warning("Vinogradarstvo: sadnja neuspesna - nevalidni podaci.");
                    return VinogradarstvoPomocneMetode.PraznaLoza();
                }
                VinovaLoza loza = new VinovaLoza();
                loza.Naziv = naziv;
                loza.GodinaSadnje = godinaSadnje;
                loza.RegionUzgoja = regionUzgoja;
                loza.FazaZrelosti = FazaZrelosti.Posadjena;
                double brix = VinogradarstvoPomocneMetode.GenerisiNasumicanNivoSecera();
                loza.NivoSecera = VinogradarstvoPomocneMetode.OgranicenjeBrix(brix);
                VinovaLoza sacuvana = vinoveLozeRepo.DodajVinovuLozu(loza);
                if (VinogradarstvoPomocneMetode.JePraznaLoza(sacuvana))
                {
                    logger.Error("Vinogradarstvo: cuvanje loze neuspesno.");
                    return VinogradarstvoPomocneMetode.PraznaLoza();
                }

                logger.Info("Vinogradarstvo: sadnja uspesna. LozaId=" + sacuvana.Id);
                return sacuvana;
            }
            catch
            {
                logger.Error("Vinogradarstvo: greska tokom sadnje loze.");
                return VinogradarstvoPomocneMetode.PraznaLoza();
            }
        }

        public VinovaLoza PromeniNivoSeceraZaProcenat(VinovaLoza loza, double procenat)
        {
            try
            {
                if (VinogradarstvoPomocneMetode.JePraznaLoza(loza) || !VinogradarstvoPomocneMetode.ValidanProcenat(procenat))
                {
                    logger.Warning("Vinogradarstvo: promena secera neuspesna.");
                    return VinogradarstvoPomocneMetode.PraznaLoza();
                }
                double novi = loza.NivoSecera * (1.0 + (procenat / 100.0));
                novi = VinogradarstvoPomocneMetode.OgranicenjeBrix(novi);
                bool ok = vinoveLozeRepo.AzurirajNivoSecera(loza.Id, novi);
                if (!ok)
                {
                    logger.Error("Vinogradarstvo: azuriranje secera neuspesno.");
                    return VinogradarstvoPomocneMetode.PraznaLoza();
                }
                loza.NivoSecera = novi;
                logger.Info("Vinogradarstvo: nivo secera azuriran.");
                return loza;
            }
            catch
            {
                logger.Error("Vinogradarstvo: greska pri promeni secera.");
                return VinogradarstvoPomocneMetode.PraznaLoza();
            }
        }
        public IEnumerable<VinovaLoza> OberiLozeJedneSorte(string naziv, int brojLoza)
        {
            try
            {
                List<VinovaLoza> obrane = new List<VinovaLoza>();
                if (!VinogradarstvoPomocneMetode.ValidanNaziv(naziv) || !VinogradarstvoPomocneMetode.ValidanBroj(brojLoza))
                    return obrane;
                foreach (VinovaLoza l in vinoveLozeRepo.SveVinoveLoze())
                {
                    if (obrane.Count >= brojLoza)
                        break;
                    if (l != null && l.Naziv == naziv &&
                        l.FazaZrelosti == FazaZrelosti.SpremnaZaBerbu)
                    {
                        bool ok = vinoveLozeRepo.AzurirajFazuZrelosti(l.Id, FazaZrelosti.Obrana);
                        if (!ok)
                            return new List<VinovaLoza>();
                        l.FazaZrelosti = FazaZrelosti.Obrana;
                        obrane.Add(l);
                    }
                }
                return obrane;
            }
            catch
            {
                logger.Error("Vinogradarstvo: greska tokom berbe.");
                return new List<VinovaLoza>();
            }
        }
        public VinovaLoza PosadiLozuZaBalansiranje(string naziv, int godinaSadnje, string regionUzgoja, double nivoSeceraObraneLoze)
        {
            try
            {
                VinovaLoza novaLoza = PosadiNovuLozu(naziv, godinaSadnje, regionUzgoja);
                if (VinogradarstvoPomocneMetode.JePraznaLoza(novaLoza))
                    return VinogradarstvoPomocneMetode.PraznaLoza();

                double balansirani = VinogradarstvoPomocneMetode.IzracunajBalansiraniNivoSecera(novaLoza.NivoSecera, nivoSeceraObraneLoze);
                balansirani = VinogradarstvoPomocneMetode.OgranicenjeBrix(balansirani);
                if (balansirani == novaLoza.NivoSecera)
                    return novaLoza;
                bool ok = vinoveLozeRepo.AzurirajNivoSecera(novaLoza.Id, balansirani);
                if (!ok)
                    return VinogradarstvoPomocneMetode.PraznaLoza();
                novaLoza.NivoSecera = balansirani;
                return novaLoza;
            }
            catch
            {
                logger.Error("Vinogradarstvo: greska tokom balansiranja.");
                return VinogradarstvoPomocneMetode.PraznaLoza();
            }
        }
    }
}
