using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Tests.Domain
{
    [TestFixture]
    public class PaletaTests
    {
        [Test]
        [TestCase("PAL-001", "Novi Sad", StatusPalete.Upakovana)]
        [TestCase("PAL-002", "Beograd", StatusPalete.Otpremljena)]
        [TestCase("PAL-003", "Subotica", StatusPalete.Raspakovana)]
        public void KonstruktorOkej(string sifra, string adresaOdredista, StatusPalete status)
        {
            Guid vinskiPodrumId = Guid.NewGuid();
            List<Guid> vinaIds = new List<Guid>
            {
                Guid.NewGuid(),
                Guid.NewGuid()
            };

            Paleta paleta = new(sifra, adresaOdredista, vinskiPodrumId, vinaIds, status);

            Assert.That(paleta, Is.Not.Null);
            Assert.That(paleta.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(paleta.Sifra, Is.EqualTo(sifra));
            Assert.That(paleta.AdresaOdredista, Is.EqualTo(adresaOdredista));
            Assert.That(paleta.VinskiPodrumId, Is.EqualTo(vinskiPodrumId));
            Assert.That(paleta.VinaIds, Is.EqualTo(vinaIds));
            Assert.That(paleta.Status, Is.EqualTo(status));
        }
    }
}
