using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using System;

namespace Tests.Domain
{
    [TestFixture]
    public class VinoTests
    {
        [Test]
        [TestCase("Vino A", KategorijaVina.StolnoVino, 0.75, 1200)]
        [TestCase("Vino B", KategorijaVina.KvalitetnoVino, 1.0, 2200)]
        [TestCase("Vino C", KategorijaVina.PremiumVino, 0.5, 4500)]
        public void KonstruktorOkej(string naziv, KategorijaVina kategorija, double zapremina, double cena)
        {
            Guid vinovaLozaId = Guid.NewGuid();
            DateTime datumFlasiranja = new DateTime(2025, 3, 10);
            string sifraSerije = "VN-2025-" + vinovaLozaId.ToString();

            Vino vino = new(naziv, kategorija, zapremina, sifraSerije, vinovaLozaId, datumFlasiranja, cena);

            Assert.That(vino, Is.Not.Null);
            Assert.That(vino.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(vino.Naziv, Is.EqualTo(naziv));
            Assert.That(vino.Kategorija, Is.EqualTo(kategorija));
            Assert.That(vino.Zapremina, Is.EqualTo(zapremina));
            Assert.That(vino.SifraSerije, Is.EqualTo(sifraSerije));
            Assert.That(vino.VinovaLozaId, Is.EqualTo(vinovaLozaId));
            Assert.That(vino.DatumFlasiranja, Is.EqualTo(datumFlasiranja));
            Assert.That(vino.Cena, Is.EqualTo(cena));
        }
    }
}
