using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class KorisnikTests
    {
        [Test]
        [TestCase("enolog1", "lozinka123", "Petar Petrovic", TipKorisnika.GlavniEnolog)]
        [TestCase("kelar1", "tajna456", "Marko Markovic", TipKorisnika.KelarMajstor)]
        public void KonstruktorOkej(string korisnickoIme, string lozinka, string imePrezime, TipKorisnika tipKorisnika)
        {
            Korisnik korisnik = new(korisnickoIme, lozinka, imePrezime, tipKorisnika);

            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(korisnickoIme));
            Assert.That(korisnik.Lozinka, Is.EqualTo(lozinka));
            Assert.That(korisnik.ImePrezime, Is.EqualTo(imePrezime));
            Assert.That(korisnik.Uloga, Is.EqualTo(tipKorisnika));
        }
    }
}
