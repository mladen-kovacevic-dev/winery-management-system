using System;
using System.Collections.Generic;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.PomocneMetode;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.PakovanjeServisi
{
    public class PakovanjeServis : IPakovanjeServis
    {
        private readonly IVinaRepozitorijum vinaRepo;
        private readonly IPaleteRepozitorijum paleteRepo;
        private readonly ISkladistenjeServis skladistenjeServis;
        private readonly ILoggerServis logger;

        public PakovanjeServis( IVinaRepozitorijum vinaRepozitorijum, IPaleteRepozitorijum paleteRepozitorijum, ISkladistenjeServis skladistenjeServis, ILoggerServis loggerServis)
        {
            vinaRepo = vinaRepozitorijum;
            paleteRepo = paleteRepozitorijum;
            this.skladistenjeServis = skladistenjeServis;
            logger = loggerServis;
        }

        public (bool, Paleta) UpakujVinaUPaletu(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaOdredista, Guid vinskiPodrumId)
        {
            try
            {
                logger.Info("Pakovanje: upakuj u paletu. Naziv=" + nazivVina + ", Kategorija=" + kategorija + ", BrojFlasa=" + brojFlasa + ", Zapremina=" + zapreminaFlase + ", Adresa=" + adresaOdredista + ", PodrumId=" + vinskiPodrumId);

                if (!PakovanjePomocneMetode.UlazValidanZaPakovanje(nazivVina, adresaOdredista, vinskiPodrumId, brojFlasa, zapreminaFlase))
                {
                    logger.Warning("Pakovanje: neuspesno - nevalidan ulaz.");
                    return (false, PakovanjePomocneMetode.PraznaPaleta());
                }
                HashSet<Guid> zauzetaVina = new HashSet<Guid>();
                foreach (Paleta p in paleteRepo.SvePalete())
                {
                    if (p != null && p.VinaIds != null)
                    {
                        for (int i = 0; i < p.VinaIds.Count; i++)
                            zauzetaVina.Add(p.VinaIds[i]);
                    }
                }
                List<Vino> dostupna = new List<Vino>();
                foreach (Vino v in vinaRepo.SvaVina())
                {
                    if (PakovanjePomocneMetode.VinoOdgovaraZaPakovanje(v, nazivVina, kategorija, zapreminaFlase) &&
                        !zauzetaVina.Contains(v.Id))
                    {
                        dostupna.Add(v);
                        if (dostupna.Count >= brojFlasa)
                            break;
                    }
                }
                if (dostupna.Count < brojFlasa)
                {
                    logger.Warning("Pakovanje: neuspesno - nema dovoljno dostupnih vina. Dostupno=" + dostupna.Count + ", Trazeno=" + brojFlasa);
                    return (false, PakovanjePomocneMetode.PraznaPaleta());
                }
                List<Vino> zaPakovanje = new List<Vino>();
                for (int i = 0; i < brojFlasa; i++)
                    zaPakovanje.Add(dostupna[i]);
                Paleta paleta = PakovanjePomocneMetode.KreirajPaletu(adresaOdredista, vinskiPodrumId, zaPakovanje);
                Paleta sacuvana = paleteRepo.DodajPaletu(paleta);
                if (!PakovanjePomocneMetode.PaletaValidna(sacuvana))
                {
                    logger.Error("Pakovanje: neuspesno - cuvanje palete nije uspelo.");
                    return (false, PakovanjePomocneMetode.PraznaPaleta());
                }
                logger.Info("Pakovanje: uspesno. Paleta=" + sacuvana.Sifra + ", BrojVina=" + sacuvana.VinaIds.Count);
                return (true, sacuvana);
            }
            catch
            {
                logger.Error("Pakovanje: greska tokom pakovanja vina u paletu.");
                return (false, PakovanjePomocneMetode.PraznaPaleta());
            }
        }

        public (bool, Paleta) PosaljiPrvuDostupnuUpakovanuPaletu(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaOdredista, Guid vinskiPodrumId)
        {
            try
            {
                logger.Info("Pakovanje: posalji prvu dostupnu upakovanu paletu. Adresa=" + adresaOdredista + ", PodrumId=" + vinskiPodrumId);
                if (!PakovanjePomocneMetode.UlazValidanZaSlanje(nazivVina, adresaOdredista, vinskiPodrumId, brojFlasa, zapreminaFlase))
                {
                    logger.Warning("Pakovanje: slanje neuspesno - nevalidan ulaz.");
                    return (false, PakovanjePomocneMetode.PraznaPaleta());
                }
                Paleta kandidat = PronadjiPrvuUpakovanuPaletu(adresaOdredista, vinskiPodrumId);
                if (PakovanjePomocneMetode.JePraznaPaleta(kandidat))
                {
                    logger.Warning("Pakovanje: nema upakovane palete - pokusavam pakovanje nove.");
                    (bool upakovano, Paleta nova) = UpakujVinaUPaletu(nazivVina, kategorija, brojFlasa, zapreminaFlase, adresaOdredista, vinskiPodrumId);
                    if (!upakovano)
                    {
                        logger.Error("Pakovanje: slanje neuspesno - pakovanje nove palete nije uspelo.");
                        return (false, PakovanjePomocneMetode.PraznaPaleta());
                    }
                    kandidat = nova;
                }
                kandidat.Status = StatusPalete.Otpremljena;
                bool prihvaceno = skladistenjeServis.PrihvatiOtpremljenuPaletu(kandidat);
                if (!prihvaceno)
                {
                    logger.Error("Pakovanje: slanje neuspesno - skladistenje nije prihvatilo paletu: " + kandidat.Sifra);
                    kandidat.Status = StatusPalete.Upakovana;
                    return (false, PakovanjePomocneMetode.PraznaPaleta());
                }
                bool azurirano = paleteRepo.AzurirajStatusPalete(kandidat.Id, StatusPalete.Otpremljena);
                if (!azurirano)
                {
                    logger.Error("Pakovanje: slanje neuspesno - azuriranje statusa u repo nije uspelo. Paleta=" + kandidat.Sifra);
                    return (false, PakovanjePomocneMetode.PraznaPaleta());
                }
                logger.Info("Pakovanje: slanje uspesno. Paleta=" + kandidat.Sifra);
                return (true, kandidat);
            }
            catch
            {
                logger.Error("Pakovanje: greska tokom slanja palete.");
                return (false, PakovanjePomocneMetode.PraznaPaleta());
            }
        }
        private Paleta PronadjiPrvuUpakovanuPaletu(string adresaOdredista, Guid vinskiPodrumId)
        {
            foreach (Paleta p in paleteRepo.SvePalete())
            {
                if (PakovanjePomocneMetode.JeUpakovanaPaletaZa(p, adresaOdredista, vinskiPodrumId))
                {
                    logger.Info("Pakovanje: pronadjena upakovana paleta: " + p.Sifra);
                    return p;
                }
            }
            return PakovanjePomocneMetode.PraznaPaleta();
        }
    }
}
