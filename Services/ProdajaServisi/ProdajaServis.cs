using System;
using System.Collections.Generic;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.PomocneMetode;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.ProdajaServisi
{
    public class ProdajaServis : IProdajaServis
    {
        private readonly IProizvodnjaVinaServis proizvodnjaVinaServis;
        private readonly IPakovanjeServis pakovanjeServis;
        private readonly IVinaRepozitorijum vinaRepo;
        private readonly IFaktureRepozitorijum faktureRepo;
        private readonly ILoggerServis logger;

        public ProdajaServis(IProizvodnjaVinaServis proizvodnjaVinaServis, IPakovanjeServis pakovanjeServis, IVinaRepozitorijum vinaRepozitorijum, IFaktureRepozitorijum faktureRepozitorijum, ILoggerServis loggerServis)
        {
            this.proizvodnjaVinaServis = proizvodnjaVinaServis;
            this.pakovanjeServis = pakovanjeServis;
            vinaRepo = vinaRepozitorijum;
            faktureRepo = faktureRepozitorijum;
            logger = loggerServis;
        }
        public (bool, string) ProdajVino(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaProdaje, Guid vinskiPodrumId, TipProdaje tipProdaje, NacinPlacanja nacinPlacanja)
        {
            try
            {
                logger.Info("Prodaja: zahtev. Naziv=" + nazivVina + ", Kategorija=" + kategorija + ", BrojFlasa=" + brojFlasa + ", Zapremina=" + zapreminaFlase + ", Adresa=" + adresaProdaje + ", PodrumId=" + vinskiPodrumId);
                (bool okUlaz, string porukaUlaz) = ProdajaPomocneMetode.ValidirajUlaz(nazivVina, adresaProdaje, brojFlasa, zapreminaFlase, vinskiPodrumId);
                if (!okUlaz)
                {
                    logger.Warning("Prodaja: neuspesno - " + porukaUlaz);
                    return (false, porukaUlaz);
                }
                (bool okStavke, string porukaStavke, List<StavkaFakture> stavke, double ukupanIznos) = PrikupiStavkeFakture(nazivVina, kategorija, brojFlasa, zapreminaFlase, adresaProdaje, vinskiPodrumId);
                if (!okStavke)
                {
                    logger.Warning("Prodaja: neuspesno - " + porukaStavke);
                    return (false, porukaStavke);
                }
                Faktura faktura = ProdajaPomocneMetode.KreirajFakturu(stavke, tipProdaje, nacinPlacanja, ukupanIznos);
                logger.Info("Prodaja: izracunat ukupan iznos=" + faktura.UkupanIznos + ", Stavki=" + faktura.Stavke.Count);
                Faktura sacuvana = faktureRepo.DodajFakturu(faktura);
                if (sacuvana == null || sacuvana.Id == Guid.Empty)
                {
                    logger.Error("Prodaja: neuspesno - faktura nije sacuvana.");
                    return (false, "Greska: faktura nije sacuvana.");
                }
                logger.Info("Prodaja: uspesno. FakturaId=" + sacuvana.Id);
                return (true, "Prodaja uspesna. Stavki: " + stavke.Count + ". FakturaId: " + sacuvana.Id);
            }
            catch
            {
                logger.Error("Prodaja: greska tokom prodaje.");
                return (false, "Greska tokom prodaje.");
            }
        }
        public IEnumerable<Vino> PregledKataloga()
        {
            try
            {
                logger.Info("Prodaja: pregled kataloga.");
                return vinaRepo.SvaVina();
            }
            catch
            {
                logger.Error("Prodaja: greska pri pregledu kataloga.");
                return new List<Vino>();
            }
        }
        public IEnumerable<Faktura> PregledSvihFaktura()
        {
            try
            {
                logger.Info("Prodaja: zahtev za pregled faktura.");
                return faktureRepo.SveFakture();
            }
            catch
            {
                logger.Error("Prodaja: greska pri pregledu faktura.");
                return new List<Faktura>();
            }
        }
        public (bool, string, List<StavkaFakture>, double) PrikupiStavkeFakture(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaProdaje, Guid vinskiPodrumId)
        {
            Dictionary<string, StavkaFakture> mapaStavki = new Dictionary<string, StavkaFakture>();
            int ukupnoProdatih = 0;
            double ukupanIznos = 0;
            while (ukupnoProdatih < brojFlasa)
            {
                int preostalo = brojFlasa - ukupnoProdatih;
                (bool poslato, Paleta poslataPaleta) = pakovanjeServis.PosaljiPrvuDostupnuUpakovanuPaletu(nazivVina, kategorija, preostalo, zapreminaFlase, adresaProdaje, vinskiPodrumId);
                if (!poslato)
                {
                    logger.Warning("Prodaja: nema dovoljno na stanju, pokrecem proizvodnju. Fali=" + preostalo);
                    if (proizvodnjaVinaServis == null)  return (false, "Nema dovoljno vina na stanju (proizvodnja nije dostupna).", new List<StavkaFakture>(), 0);
                    bool proizvedeno = proizvodnjaVinaServis.ZapocniFermentaciju(nazivVina, kategorija, preostalo, zapreminaFlase);
                    if (!proizvedeno) return (false, "Nema dovoljno vina, a proizvodnja nije uspela.", new List<StavkaFakture>(), 0);
                    (poslato, poslataPaleta) = pakovanjeServis.PosaljiPrvuDostupnuUpakovanuPaletu(nazivVina, kategorija, preostalo, zapreminaFlase, adresaProdaje, vinskiPodrumId);
                    if (!poslato) return (false, "Proizvodnja je pokrenuta, ali pakovanje i dalje ne moze da obezbedi vina.", new List<StavkaFakture>(), 0);
                }
                if (poslataPaleta == null || string.IsNullOrWhiteSpace(poslataPaleta.Sifra))
                    return (false, "Greska: nije obezbedjena validna paleta.", new List<StavkaFakture>(), 0);
                if (poslataPaleta.VinaIds == null || poslataPaleta.VinaIds.Count == 0)
                    return (false, "Greska: poslata paleta je prazna.", new List<StavkaFakture>(), 0);
                for (int i = 0; i < poslataPaleta.VinaIds.Count && ukupnoProdatih < brojFlasa; i++)
                {
                    Guid vinoId = poslataPaleta.VinaIds[i];
                    Vino v = vinaRepo.PronadjiVinoPoId(vinoId);
                    if (v == null)
                        continue;
                    if (v.Naziv != nazivVina || v.Kategorija != kategorija || v.Zapremina != zapreminaFlase)
                        continue;
                    string kljuc = ProdajaPomocneMetode.NapraviKljuc(v.Naziv, v.Kategorija, v.Zapremina, v.Cena);
                    if (!mapaStavki.ContainsKey(kljuc))
                        mapaStavki[kljuc] = new StavkaFakture(v.Naziv, v.Kategorija, v.Zapremina, 0, v.Cena);
                    mapaStavki[kljuc].Kolicina = mapaStavki[kljuc].Kolicina + 1;
                    ukupnoProdatih++;
                    ukupanIznos += v.Cena;
                }
                logger.Info("Prodaja: trenutno prodatih=" + ukupnoProdatih + " / " + brojFlasa);
            }
            List<StavkaFakture> stavke = new List<StavkaFakture>();
            foreach (KeyValuePair<string, StavkaFakture> kv in mapaStavki)
                stavke.Add(kv.Value);
            return (true, "", stavke, ukupanIznos);
        }
    }
}
