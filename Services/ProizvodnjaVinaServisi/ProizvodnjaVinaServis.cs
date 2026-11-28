using Domain.Enumeracije;
using Domain.Modeli;
using Domain.PomocneMetode;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System;
using System.Collections.Generic;

namespace Services.ProizvodnjaVinaServisi
{
    public class ProizvodnjaVinaServis : IProizvodnjaVinaServis
    {
        private readonly IVinogradarstvoServis vinogradarstvoServis;
        private readonly IVinaRepozitorijum vinaRepo;
        private readonly ILoggerServis logger;

        public ProizvodnjaVinaServis(IVinogradarstvoServis vinogradarstvoServis, IVinaRepozitorijum vinaRepozitorijum, ILoggerServis loggerServis)
        {
            this.vinogradarstvoServis = vinogradarstvoServis;
            vinaRepo = vinaRepozitorijum;
            logger = loggerServis;
        }

        public bool ZapocniFermentaciju(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase)
        {
            try
            {
                logger.Info("Proizvodnja: zapocni fermentaciju. Naziv=" + nazivVina + ", Kategorija=" + kategorija + ", BrojFlasa=" + brojFlasa + ", Zapremina=" + zapreminaFlase);
                if (!ProizvodnjaVinaPomocneMetode.ValidanZahtev(nazivVina, brojFlasa, zapreminaFlase))
                {
                    logger.Warning("Proizvodnja: neuspeh - nevalidan zahtev.");
                    return false;
                }
                int potrebnoLoza = ProizvodnjaVinaPomocneMetode.IzracunajPotrebanBrojLoza(brojFlasa, zapreminaFlase);
                if (potrebnoLoza <= 0)
                {
                    logger.Warning("Proizvodnja: neuspeh - izracunato potrebnoLoza <= 0.");
                    return false;
                }
                List<VinovaLoza> lozeZaFermentaciju = ObezbediLozeZaFermentaciju(nazivVina, potrebnoLoza);
                if (lozeZaFermentaciju.Count < potrebnoLoza)
                {
                    logger.Error("Proizvodnja: neuspeh - nije obezbedjen potreban broj loza.");
                    return false;
                }
                DodajBalansLozeAkoTreba(nazivVina, lozeZaFermentaciju);
                int sacuvano = SacuvajVina(nazivVina, kategorija, brojFlasa, zapreminaFlase, lozeZaFermentaciju);
                if (sacuvano == 0)
                {
                    logger.Error("Proizvodnja: neuspeh - nijedno vino nije sacuvano.");
                    return false;
                }
                logger.Info("Proizvodnja: uspesno zavrseno. Sacuvano=" + sacuvano);
                return true;
            }
            catch
            {
                logger.Error("Proizvodnja: greska tokom fermentacije/proizvodnje vina.");
                return false;
            }
        }

        public IEnumerable<Vino> PreuzmiProizvedenaVina()
        {
            try
            {
                logger.Info("Proizvodnja: preuzmi proizvedena vina.");
                return vinaRepo.SvaVina();
            }
            catch
            {
                logger.Error("Proizvodnja: greska pri preuzimanju proizvedenih vina.");
                return new List<Vino>();
            }
        }
        private List<VinovaLoza> ObezbediLozeZaFermentaciju(string nazivVina, int potrebnoLoza)
        {
            List<VinovaLoza> rezultat = new List<VinovaLoza>();
            foreach (VinovaLoza loza in vinogradarstvoServis.OberiLozeJedneSorte(nazivVina, potrebnoLoza))
            {
                if (ProizvodnjaVinaPomocneMetode.JeValidnaLoza(loza))
                    rezultat.Add(loza);
            }
            while (rezultat.Count < potrebnoLoza)
            {
                VinovaLoza nova = vinogradarstvoServis.PosadiNovuLozu(nazivVina, ProizvodnjaVinaPomocneMetode.GodinaSadnjeTrenutna(), ProizvodnjaVinaPomocneMetode.PodrazumevaniRegion());
                if (ProizvodnjaVinaPomocneMetode.JePraznaLoza(nova))
                    return new List<VinovaLoza>();
                rezultat.Add(nova);
            }

            return rezultat;
        }

        private void DodajBalansLozeAkoTreba(string nazivVina, List<VinovaLoza> lozeZaFermentaciju)
        {
            int originalCount = lozeZaFermentaciju.Count;
            for (int i = 0; i < originalCount; i++)
            {
                VinovaLoza loza = lozeZaFermentaciju[i];
                if (!ProizvodnjaVinaPomocneMetode.PotrebnoBalansiranje(loza))
                    continue;
                VinovaLoza balans = vinogradarstvoServis.PosadiLozuZaBalansiranje(nazivVina, ProizvodnjaVinaPomocneMetode.GodinaSadnjeTrenutna(), ProizvodnjaVinaPomocneMetode.PodrazumevaniRegion(), loza.NivoSecera);
                if (ProizvodnjaVinaPomocneMetode.JePraznaLoza(balans))
                {
                    logger.Warning("Proizvodnja: balansiranje neuspesno - balans loza je prazna.");
                }
                else
                {
                    lozeZaFermentaciju.Add(balans);
                }
            }
        }
        private int SacuvajVina(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, List<VinovaLoza> lozeZaFermentaciju)
        {
            if (lozeZaFermentaciju == null || lozeZaFermentaciju.Count == 0)
                return 0;
            int sacuvano = 0;
            VinovaLoza[] nizLoza = lozeZaFermentaciju.ToArray();
            for (int i = 0; i < brojFlasa; i++)
            {
                VinovaLoza izabrana = ProizvodnjaVinaPomocneMetode.IzaberiLozuZaFlasu(i, nizLoza.Length, nizLoza);
                if (!ProizvodnjaVinaPomocneMetode.JeValidnaLoza(izabrana))
                    continue;
                Vino vino = ProizvodnjaVinaPomocneMetode.KreirajVino(nazivVina, kategorija, zapreminaFlase, izabrana.Id);
                Vino sacuvanoVino = vinaRepo.DodajVino(vino);
                if (ProizvodnjaVinaPomocneMetode.VinoJeSacuvano(sacuvanoVino))
                    sacuvano++;
            }
            return sacuvano;
        }
    }
}
