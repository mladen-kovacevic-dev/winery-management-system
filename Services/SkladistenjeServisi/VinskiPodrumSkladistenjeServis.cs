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
    public class VinskiPodrumSkladistenjeServis : ISkladistenjeServis
    {
        private readonly IPaleteRepozitorijum paleteRepo;
        private readonly ILoggerServis logger;

        public VinskiPodrumSkladistenjeServis(IPaleteRepozitorijum paleteRepo, ILoggerServis loggerServis)
        {
            this.paleteRepo = paleteRepo;
            logger = loggerServis;
        }
        public bool PrihvatiOtpremljenuPaletu(Paleta paleta)
        {
            try
            {
                logger.Info("VinskiPodrum: pokusaj prihvatanja otpremljene palete.");
                if (!SkladistenjePomocneMetode.PaletaValidna(paleta))
                {
                    logger.Warning("VinskiPodrum: prihvatanje neuspesno - paleta je nevalidna.");
                    return false;
                }
                Paleta izRepo = paleteRepo.PronadjiPaletuPoId(paleta.Id);
                if (!SkladistenjePomocneMetode.PaletaValidna(izRepo))
                {
                    logger.Warning("VinskiPodrum: prihvatanje neuspesno - paleta ne postoji u repozitorijumu. PaletaId=" + paleta.Id);
                    return false;
                }
                if (izRepo.Status != StatusPalete.Otpremljena)
                {
                    logger.Warning("VinskiPodrum: prihvatanje neuspesno - paleta nije otpremljena. Status=" + izRepo.Status);
                    return false;
                }
                logger.Info("VinskiPodrum: paleta prihvacena. Sifra=" + izRepo.Sifra);
                return true;
            }
            catch
            {
                logger.Error("VinskiPodrum: greska pri prihvatanju otpremljene palete.");
                return false;
            }
        }
        public IEnumerable<Paleta> IsporuciPaleteZaProdaju(int brojPaleta)
        {
            try
            {
                logger.Info("VinskiPodrum: zahtev za isporuku paleta. Trazeno=" + brojPaleta);
                List<Paleta> rezultat = new List<Paleta>();
                int trazeno = SkladistenjePomocneMetode.OgranicenjeBrojaPaleta(brojPaleta, SkladistenjeKonstante.MaxPaletaPoIsporuciVinskiPodrum);
                if (trazeno == 0)
                {
                    logger.Warning("VinskiPodrum: isporuka prekinuta - nevalidan brojPaleta.");
                    return rezultat;
                }
                if (trazeno != brojPaleta)
                    logger.Warning("VinskiPodrum: trazeno vise od limita, smanjujem na " + trazeno);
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
                            logger.Error("VinskiPodrum: neuspesno - status palete nije azuriran. Paleta=" + p.Sifra);
                            continue;
                        }
                        p.Status = StatusPalete.Raspakovana;
                        logger.Info("VinskiPodrum: paleta raspakovana. Sifra=" + p.Sifra);
                        rezultat.Add(p);
                    }
                }
                if (rezultat.Count == 0)
                    logger.Warning("VinskiPodrum: nema dostupnih otpremljenih paleta za isporuku.");
                else
                    logger.Info("VinskiPodrum: pronadjeno paleta za isporuku: " + rezultat.Count);
                int ms = (int)(rezultat.Count * SkladistenjeKonstante.SekundiPoPaletiVinskiPodrum * 1000);
                if (ms > 0)
                {
                    logger.Info("VinskiPodrum: priprema paleta, vreme(ms)=" + ms);
                    Thread.Sleep(ms);
                }
                logger.Info("VinskiPodrum: isporuka zavrsena. Isporuceno=" + rezultat.Count);
                return rezultat;
            }
            catch
            {
                logger.Error("VinskiPodrum: greska pri isporuci paleta.");
                return new List<Paleta>();
            }
        }
    }
}
