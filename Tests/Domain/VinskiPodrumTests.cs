using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class VinskiPodrumTests
    {
        [Test]
        public void KonstruktorBezParametara_PostavljaPodrazumevaneVrednosti()
        {
            VinskiPodrum podrum = new VinskiPodrum();

            Assert.That(podrum, Is.Not.Null);
            Assert.That(podrum.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(podrum.Naziv, Is.EqualTo(string.Empty));
            Assert.That(podrum.TemperaturaSkladistenja, Is.EqualTo(0));
            Assert.That(podrum.MaksimalanBrojPaleta, Is.EqualTo(0));
        }

        [Test]
        public void KonstruktorSaParametrima_PostavljaSveVrednosti()
        {
            string naziv = "Vinski podrum Fruska Gora";
            double temperatura = 12.5;
            int maxPaleta = 50;

            VinskiPodrum podrum = new VinskiPodrum(naziv, temperatura, maxPaleta);

            Assert.That(podrum, Is.Not.Null);
            Assert.That(podrum.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(podrum.Naziv, Is.EqualTo(naziv));
            Assert.That(podrum.TemperaturaSkladistenja, Is.EqualTo(temperatura));
            Assert.That(podrum.MaksimalanBrojPaleta, Is.EqualTo(maxPaleta));
        }
    }
}
