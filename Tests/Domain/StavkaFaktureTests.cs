using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class StavkaFaktureTests
    {
        [Test]
        public void KonstruktorBezParametara_InicijalizujePodrazumevaneVrednosti()
        {
            StavkaFakture stavka = new StavkaFakture();

            Assert.That(stavka, Is.Not.Null);
            Assert.That(stavka.NazivVina, Is.EqualTo(""));
            Assert.That(stavka.Kolicina, Is.EqualTo(0));
            Assert.That(stavka.CenaPoKomadu, Is.EqualTo(0));
            Assert.That(stavka.Iznos, Is.EqualTo(0));
        }

        [Test]
        public void KonstruktorSaParametrima_PostavljaSveVrednosti()
        {
            string naziv = "Merlo";
            KategorijaVina kategorija = KategorijaVina.StolnoVino;
            double zapremina = 0.75;
            int kolicina = 3;
            double cena = 1000;

            StavkaFakture stavka = new StavkaFakture(naziv, kategorija, zapremina, kolicina, cena);

            Assert.That(stavka.NazivVina, Is.EqualTo(naziv));
            Assert.That(stavka.Kategorija, Is.EqualTo(kategorija));
            Assert.That(stavka.ZapreminaFlase, Is.EqualTo(zapremina));
            Assert.That(stavka.Kolicina, Is.EqualTo(kolicina));
            Assert.That(stavka.CenaPoKomadu, Is.EqualTo(cena));
            Assert.That(stavka.Iznos, Is.EqualTo(3000));
        }

        [Test]
        public void Iznos_SeMenjaKadaSePromeniKolicinaIliCena()
        {
            StavkaFakture stavka = new StavkaFakture("Merlo", KategorijaVina.StolnoVino, 0.75, 2, 1200);

            Assert.That(stavka.Iznos, Is.EqualTo(2400));

            stavka.Kolicina = 5;

            Assert.That(stavka.Iznos, Is.EqualTo(6000));

            stavka.CenaPoKomadu = 1500;

            Assert.That(stavka.Iznos, Is.EqualTo(7500));
        }
    }
}
