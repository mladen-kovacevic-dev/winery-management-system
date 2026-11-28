using Domain.Enumeracije;
using Domain.Konstante;
using Domain.Modeli;
using Domain.PomocneMetode;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System.Collections.Generic;
using System.Threading;

namespace Services.SkladistenjeServisi
{
    public class LokalniKelarSkladistenjeServis : ISkladistenjeServis
    {
        private readonly IPaleteRepozitorijum paleteRepo;
        private readonly ILoggerServis logger;

        public LokalniKelarSkladistenjeServis(IPaleteRepozitorijum paleteRepo, ILoggerServis loggerServis)
        {
            this.paleteRepo = paleteRepo;
            logger = loggerServis;
        }
        public bool PrihvatiOtpremljenuPaletu(Paleta paleta)
        {
            try
            {
                logger.Info("LokalniKelar: pokusaj prihvatanja otpremljene palete.");

                if (!SkladistenjePomocneMetode.PaletaValidna(paleta))
                {
                    logger.Warning("LokalniKelar: prihvatanje neuspesno - paleta je nevalidna.");
                    return false;
                }
                Paleta izRepo = paleteRepo.PronadjiPaletuPoId(paleta.Id);
                if (!SkladistenjePomocneMetode.PaletaValidna(izRepo))
                {
                    logger.Warning("LokalniKelar: prihvatanje neuspesno - paleta ne postoji u repozitorijumu. PaletaId=" + paleta.Id);
                    return false;
                }
                if (izRepo.Status != StatusPalete.Otpremljena)
                {
                    logger.Warning("LokalniKelar: prihvatanje neuspesno - paleta nije otpremljena. Status=" + izRepo.Status);
                    return false;
                }
                logger.Info("LokalniKelar: paleta prihvacena. Sifra=" + izRepo.Sifra);
                return true;
            }
            catch
            {
                logger.Error("LokalniKelar: greska pri prihvatanju otpremljene palete.");
                return false;
            }
        }

        public IEnumerable<Paleta> IsporuciPaleteZaProdaju(int brojPaleta)
        {
            try
            {
                logger.Info("LokalniKelar: zahtev za isporuku paleta. Trazeno=" + brojPaleta);
                List<Paleta> rezultat = new List<Paleta>();
                int trazeno = SkladistenjePomocneMetode.OgranicenjeBrojaPaleta(brojPaleta, SkladistenjeKonstante.MaxPaletaPoIsporuciLokalniKelar);
                if (trazeno == 0)
                {
                    logger.Warning("LokalniKelar: isporuka prekinuta - nevalidan brojPaleta.");
                    return rezultat;
                }
                if (trazeno != brojPaleta)
                    logger.Warning("LokalniKelar: trazeno vise od limita, smanjujem na " + trazeno);

                foreach (Paleta p in paleteRepo.SvePalete())
                {
                    if (rezultat.Count >= trazeno)
                        break;
                    if (!SkladistenjePomocneMetode.PaletaValidna(p))
                        continue;
                    if (p.Status == StatusPalete.Otpremljena)
                    {
                        bool ok = paleteRepo.AzurirajStatusPalete(p.Id, StatusPalete.Raspakovana);
                        if (!ok)
                        {
                            logger.Error("LokalniKelar: neuspesno - status palete nije azuriran. Paleta=" + p.Sifra);
                            continue;
                        }
                        p.Status = StatusPalete.Raspakovana;
                        logger.Info("LokalniKelar: paleta raspakovana. Sifra=" + p.Sifra);
                        rezultat.Add(p);
                    }
                }
                if (rezultat.Count == 0)
                    logger.Warning("LokalniKelar: nema dostupnih otpremljenih paleta za isporuku.");
                else
                    logger.Info("LokalniKelar: pronadjeno paleta za isporuku: " + rezultat.Count);
                int ms = (int)(rezultat.Count * SkladistenjeKonstante.SekundiPoPaletiLokalniKelar * 1000);
                if (ms > 0)
                {
                    logger.Info("LokalniKelar: priprema paleta, vreme(ms)=" + ms);
                    Thread.Sleep(ms);
                }
                logger.Info("LokalniKelar: isporuka zavrsena. Isporuceno=" + rezultat.Count);
                return rezultat;
            }
            catch
            {
                logger.Error("LokalniKelar: greska pri isporuci paleta.");
                return new List<Paleta>();
            }
        }
    }
}
