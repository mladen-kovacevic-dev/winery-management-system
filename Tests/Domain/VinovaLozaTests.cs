using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class VinovaLozaTests
    {
        [Test]
        [TestCase("Merlo", 15.2, 2016, "Fruska gora", FazaZrelosti.Posadjena)]
        [TestCase("Merlo", 16.8, 2016, "Fruska gora", FazaZrelosti.Cveta)]
        [TestCase("Merlo", 18.4, 2016, "Fruska gora", FazaZrelosti.Zrenje)]
        [TestCase("Merlo", 20.9, 2016, "Fruska gora", FazaZrelosti.SpremnaZaBerbu)]
        [TestCase("Merlo", 22.1, 2016, "Fruska gora", FazaZrelosti.Obrana)]
        public void KonstruktorOkej(string naziv, double nivoSecera, int godinaSadnje, string regionUzgoja, FazaZrelosti fazaZrelosti)
        {
            VinovaLoza loza = new(naziv, nivoSecera, godinaSadnje, regionUzgoja, fazaZrelosti);

            Assert.That(loza, Is.Not.Null);
            Assert.That(loza.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(loza.Naziv, Is.EqualTo(naziv));
            Assert.That(loza.NivoSecera, Is.EqualTo(nivoSecera));
            Assert.That(loza.GodinaSadnje, Is.EqualTo(godinaSadnje));
            Assert.That(loza.RegionUzgoja, Is.EqualTo(regionUzgoja));
            Assert.That(loza.FazaZrelosti, Is.EqualTo(fazaZrelosti));
        }
    }
}
