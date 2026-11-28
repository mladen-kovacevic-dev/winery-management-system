using Database.BazaPodataka;
using Database.Repozitorijumi;
using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Presentation.Authentifikacija;
using Presentation.Meni;
using Services.AutenftikacioniServisi;
using Services.LoggerServisi;
using Services.PakovanjeServisi;
using Services.ProdajaServisi;
using Services.ProizvodnjaVinaServisi;
using Services.SkladistenjeServisi;
using Services.VinogradarstvoServisi;
using System;
using System.Text;

namespace Loger_Bloger
{
    public class Program
    {
        public static void Main()
        {
            // -------------------------------- Baza podataka --------------------------------
            IBazaPodataka baza = new XmlBazaPodataka("baza\\baza.xml");

            // -------------------------------- Repozitorijumi --------------------------------
            IKorisniciRepozitorijum korisniciRepozitorijum = new KorisniciRepozitorijum(baza);
            IVinoveLozeRepozitorijum vinoveLozeRepozitorijum = new VinoveLozeRepozitorijum(baza);
            IVinaRepozitorijum vinaRepozitorijum = new VinaRepozitorijum(baza);
            IPaleteRepozitorijum paleteRepozitorijum = new PaleteRepozitorijum(baza);
            IFaktureRepozitorijum faktureRepozitorijum = new FaktureRepozitorijum(baza);
            IVinskiPodrumiRepozitorijum vinskiPodrumiRepozitorijum = new VinskiPodrumiRepozitorijum(baza);

            // -------------------------------- Logger servis --------------------------------
            ILoggerServis logger = new LoggerServis();

            // -------------------------------- Servisi --------------------------------
            IAutentifikacijaServis autentifikacijaServis = new AutentifikacioniServis(korisniciRepozitorijum, logger);
            IVinogradarstvoServis vinogradarstvoServis = new VinogradarstvoServis(vinoveLozeRepozitorijum, logger);
            IProizvodnjaVinaServis proizvodnjaVinaServis = new ProizvodnjaVinaServis(vinogradarstvoServis, vinaRepozitorijum, logger);
            ISkladistenjeServis skladistenjeVinskiPodrum = new VinskiPodrumSkladistenjeServis(paleteRepozitorijum, logger);
            ISkladistenjeServis skladistenjeLokalniKelar = new LokalniKelarSkladistenjeServis(paleteRepozitorijum, logger);
            IPakovanjeServis pakovanjeServis = new PakovanjeServis(vinaRepozitorijum, paleteRepozitorijum, skladistenjeVinskiPodrum, logger);
            ISkladistenjeServis vinskiPodrumServis = new VinskiPodrumSkladistenjeServis (paleteRepozitorijum, logger);
            ISkladistenjeServis lokalniKelarServis = new LokalniKelarSkladistenjeServis(paleteRepozitorijum, logger);
            IProdajaServis prodajaServis = new ProdajaServis(proizvodnjaVinaServis, pakovanjeServis, vinaRepozitorijum, faktureRepozitorijum, logger);


            // -------------------------------- Seed ----------------------------------------------
            SeedPodaci.UbaciInicijalnePodatke(korisniciRepozitorijum, vinoveLozeRepozitorijum, vinaRepozitorijum, paleteRepozitorijum, faktureRepozitorijum, vinskiPodrumiRepozitorijum);



            // -------------------------------- Prezentacioni sloj --------------------------------
            AutentifikacioniMeni am = new AutentifikacioniMeni(autentifikacijaServis);
            Korisnik prijavljen = new Korisnik();


            var rezultat = am.Pokreni();

            if (!rezultat.uspesno)
                return;

            Korisnik korisnik = rezultat.korisnik;
            prijavljen = korisnik;

            Console.Clear();

            Console.WriteLine($"Uspešno ste prijavljeni kao: {prijavljen.ImePrezime} ({prijavljen.Uloga})");
            OpcijeMeni opcijeMeni = new OpcijeMeni(prijavljen, prodajaServis, vinskiPodrumiRepozitorijum);

            OpcijeMeni meni = opcijeMeni;
            meni.PrikaziMeni();
        }
    }
}
