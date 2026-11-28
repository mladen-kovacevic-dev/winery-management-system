using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Tests.Domain
{
    [TestFixture]
    public class FakturaTests
    {
        [Test]
        public void KonstruktorBezParametara_InicijalizujePolja()
        {
            Faktura faktura = new Faktura();

            Assert.That(faktura, Is.Not.Null);
            Assert.That(faktura.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(faktura.Stavke, Is.Not.Null);
            Assert.That(faktura.Stavke.Count, Is.EqualTo(0));
            Assert.That(faktura.UkupanIznos, Is.EqualTo(0));
        }

        [Test]
        public void KonstruktorSaParametrima_PostavljaVrednosti()
        {
            TipProdaje tipProdaje = TipProdaje.DiskontPica;
            NacinPlacanja nacinPlacanja = NacinPlacanja.Gotovina;

            List<StavkaFakture> stavke = new List<StavkaFakture>
            {
                new StavkaFakture("Merlo", KategorijaVina.StolnoVino, 0.75, 2, 1000)
            };

            double ukupanIznos = 2000;

            Faktura faktura = new Faktura(tipProdaje, nacinPlacanja, stavke, ukupanIznos);

            Assert.That(faktura.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(faktura.TipProdaje, Is.EqualTo(tipProdaje));
            Assert.That(faktura.NacinPlacanja, Is.EqualTo(nacinPlacanja));
            Assert.That(faktura.Stavke, Is.EqualTo(stavke));
            Assert.That(faktura.Stavke.Count, Is.EqualTo(1));
            Assert.That(faktura.UkupanIznos, Is.EqualTo(ukupanIznos));
        }

        [Test]
        public void Stavke_MoguSeDodavati()
        {
            Faktura faktura = new Faktura();

            faktura.Stavke.Add(new StavkaFakture("Merlo", KategorijaVina.StolnoVino, 0.75, 1, 1000));

            Assert.That(faktura.Stavke.Count, Is.EqualTo(1));
        }
    }
}
