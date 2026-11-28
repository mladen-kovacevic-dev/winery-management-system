using System;
using System.Collections.Generic;
using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.PomocneMetode
{
    public static class PakovanjePomocneMetode
    {
        private const string PREFIX_SIFRA = "PL-2025-";
        public static bool UlazValidanZaPakovanje(string nazivVina, string adresaOdredista, Guid vinskiPodrumId, int brojFlasa, double zapreminaFlase)
        {
            return UlazValidan(nazivVina, adresaOdredista, vinskiPodrumId, brojFlasa, zapreminaFlase);
        }
        public static bool UlazValidanZaSlanje(string nazivVina, string adresaOdredista, Guid vinskiPodrumId, int brojFlasa, double zapreminaFlase)
        {
            return UlazValidan(nazivVina, adresaOdredista, vinskiPodrumId, brojFlasa, zapreminaFlase);
        }
        private static bool UlazValidan(string nazivVina, string adresaOdredista, Guid vinskiPodrumId, int brojFlasa, double zapreminaFlase)
        {
            if (string.IsNullOrWhiteSpace(nazivVina))
                return false;
            if (string.IsNullOrWhiteSpace(adresaOdredista))
                return false;
            if (vinskiPodrumId == Guid.Empty)
                return false;
            if (brojFlasa <= 0)
                return false;
            if (!ProizvodnjaVinaPomocneMetode.DozvoljenaZapremina(zapreminaFlase))
                return false;

            return true;
        }
        public static Paleta PraznaPaleta()
        {
            Paleta p = new Paleta();
            p.Id = Guid.Empty;
            p.Sifra = "";
            return p;
        }
        public static bool JePraznaPaleta(Paleta p)
        {
            return p == null || p.Id == Guid.Empty || string.IsNullOrWhiteSpace(p.Sifra);
        }
        public static bool JeUpakovanaPaletaZa(Paleta p, string adresaOdredista, Guid vinskiPodrumId)
        {
            if (p == null)
                return false;
            return p.Status == StatusPalete.Upakovana && p.VinskiPodrumId == vinskiPodrumId && p.AdresaOdredista == adresaOdredista;
        }
        public static bool VinoOdgovaraZaPakovanje(Vino v, string nazivVina, KategorijaVina kategorija, double zapreminaFlase)
        {
            if (v == null)
                return false;
            if (v.Id == Guid.Empty)
                return false;
            return v.Naziv == nazivVina && v.Kategorija == kategorija && v.Zapremina == zapreminaFlase;
        }
        public static List<Guid> IzvuciVinaIds(List<Vino> vina)
        {
            List<Guid> ids = new List<Guid>();
            if (vina == null)
                return ids;
            for (int i = 0; i < vina.Count; i++)
                ids.Add(vina[i].Id);
            return ids;
        }

        public static Paleta KreirajPaletu(string adresaOdredista, Guid vinskiPodrumId, List<Vino> vina)
        {
            Paleta paleta = new Paleta();
            paleta.Id = Guid.NewGuid();
            paleta.Sifra = FormirajSifruPalete(paleta.Id);
            paleta.AdresaOdredista = adresaOdredista;
            paleta.VinskiPodrumId = vinskiPodrumId;

            paleta.Status = StatusPalete.Upakovana;
            paleta.VinaIds = new List<Guid>();
            if (vina != null)
            {
                for (int i = 0; i < vina.Count; i++)
                    paleta.VinaIds.Add(vina[i].Id);
            }
            return paleta;
        }

        public static bool PaletaValidna(Paleta p)
        {
            if (p == null)
                return false;
            if (p.Id == Guid.Empty)
                return false;
            if (string.IsNullOrWhiteSpace(p.Sifra))
                return false;
            return true;
        }
        public static string FormirajSifruPalete(Guid paletaId)
        {
            return PREFIX_SIFRA + paletaId;
        }
    }
}
