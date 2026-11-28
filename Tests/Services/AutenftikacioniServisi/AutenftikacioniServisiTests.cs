using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.AutenftikacioniServisi;
using System;

namespace Tests.Services.AutenftikacioniServisi
{
    [TestFixture]
    public class AutentifikacioniServisTests
    {
        private Mock<IKorisniciRepozitorijum> _korisniciRepo = null!;
        private Mock<ILoggerServis> _logger = null!;
        private AutentifikacioniServis _servis = null!;

        [SetUp]
        public void Setup()
        {
            _korisniciRepo = new Mock<IKorisniciRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _servis = new AutentifikacioniServis(_korisniciRepo.Object, _logger.Object);
        }

        #region Prijava Tests

        [Test]
        public void Prijava_PraznoKorisnickoImeIliLozinka_VracaFalseILogujeWarning()
        {
            var (ok1, korisnik1) = _servis.Prijava("", "pass");
            var (ok2, korisnik2) = _servis.Prijava("user", "");
            var (ok3, korisnik3) = _servis.Prijava("   ", "pass");
            var (ok4, korisnik4) = _servis.Prijava("user", "   ");

            Assert.That(ok1, Is.False);
            Assert.That(ok2, Is.False);
            Assert.That(ok3, Is.False);
            Assert.That(ok4, Is.False);

            Assert.That(korisnik1, Is.Not.Null);
            Assert.That(korisnik1.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Warning("Prijava neuspesna - prazno korisnicko ime ili lozinka."), Times.Exactly(4));

            _korisniciRepo.Verify(x => x.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void Prijava_KorisnikNijePronadjen_VracaFalseILogujeWarning()
        {
            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera")).Returns((Korisnik)null!);

            var (ok, korisnik) = _servis.Prijava("pera", "123");

            Assert.That(ok, Is.False);
            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Warning("Prijava neuspesna - korisnik nije pronadjen: pera"), Times.Once);
        }

        [Test]
        public void Prijava_KorisnikVracenAliPraznoKorisnickoIme_VracaFalseILogujeWarning()
        {
            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera")).Returns(new Korisnik()); 

            var (ok, korisnik) = _servis.Prijava("pera", "123");

            Assert.That(ok, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Warning("Prijava neuspesna - korisnik nije pronadjen: pera"), Times.Once);
        }

        [Test]
        public void Prijava_PogresnaLozinka_VracaFalseILogujeWarning()
        {
            var postojeci = new Korisnik("pera", "tacna", "Pera Peric", TipKorisnika.GlavniEnolog);

            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera")).Returns(postojeci);

            var (ok, korisnik) = _servis.Prijava("pera", "pogresna");

            Assert.That(ok, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Warning("Prijava neuspesna - pogresna lozinka za korisnika: pera"), Times.Once);
        }

        [Test]
        public void Prijava_Uspesna_VracaTrueIVracaKorisnikaILogujeInfo()
        {
            var postojeci = new Korisnik("pera", "123", "Pera Peric", TipKorisnika.KelarMajstor);

            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera")).Returns(postojeci);

            var (ok, korisnik) = _servis.Prijava("pera", "123");

            Assert.That(ok, Is.True);
            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo("pera"));
            Assert.That(korisnik.Lozinka, Is.EqualTo("123"));
            Assert.That(korisnik.Uloga, Is.EqualTo(TipKorisnika.KelarMajstor));

            _logger.Verify(x => x.Info("Prijava uspesna za korisnika: pera"), Times.Once);
        }

        [Test]
        public void Prijava_IzuzetakURepo_LogujeErrorIVracaFalse()
        {
            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>())).Throws(new Exception("Test exception"));

            var (ok, korisnik) = _servis.Prijava("pera", "123");

            Assert.That(ok, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Error("Greska tokom prijave korisnika: pera"), Times.Once);
        }

        #endregion

        #region Registracija Tests

        [Test]
        public void Registracija_NoviKorisnikNull_VracaFalseILogujeWarning()
        {
            var (ok, korisnik) = _servis.Registracija(null!);

            Assert.That(ok, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));
            _logger.Verify(x => x.Warning("Registracija neuspesna - prazno korisnicko ime ili lozinka."), Times.Once);

            _korisniciRepo.Verify(x => x.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>()), Times.Never);
            _korisniciRepo.Verify(x => x.DodajKorisnika(It.IsAny<Korisnik>()), Times.Never);
        }

        [Test]
        public void Registracija_PraznoKorisnickoImeIliLozinka_VracaFalseILogujeWarning()
        {
            var k1 = new Korisnik("", "123", "Pera Peric", TipKorisnika.GlavniEnolog);
            var k2 = new Korisnik("pera", "", "Pera Peric", TipKorisnika.GlavniEnolog);

            var (ok1, r1) = _servis.Registracija(k1);
            var (ok2, r2) = _servis.Registracija(k2);

            Assert.That(ok1, Is.False);
            Assert.That(ok2, Is.False);

            _logger.Verify(x => x.Warning("Registracija neuspesna - prazno korisnicko ime ili lozinka."), Times.Exactly(2));

            _korisniciRepo.Verify(x => x.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>()), Times.Never);
            _korisniciRepo.Verify(x => x.DodajKorisnika(It.IsAny<Korisnik>()), Times.Never);
        }

        [Test]
        public void Registracija_KorisnickoImeVecPostoji_VracaFalseILogujeWarning()
        {
            var novi = new Korisnik("pera", "123", "Pera Peric", TipKorisnika.GlavniEnolog);
            var postojeci = new Korisnik("pera", "xxx", "Neko Nekić", TipKorisnika.KelarMajstor);

            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera")).Returns(postojeci);

            var (ok, korisnik) = _servis.Registracija(novi);

            Assert.That(ok, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Warning("Registracija neuspesna - korisnicko ime vec postoji: pera"), Times.Once);
            _korisniciRepo.Verify(x => x.DodajKorisnika(It.IsAny<Korisnik>()), Times.Never);
        }

        [Test]
        public void Registracija_Uspesna_VracaTrueIVracaDodatogKorisnikaILogujeInfo()
        {
            var novi = new Korisnik("pera", "123", "Pera Peric", TipKorisnika.KelarMajstor);

            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera")).Returns(new Korisnik()); // "prazan" => ne postoji

            _korisniciRepo.Setup(x => x.DodajKorisnika(novi)).Returns(novi);

            var (ok, korisnik) = _servis.Registracija(novi);

            Assert.That(ok, Is.True);
            Assert.That(korisnik, Is.Not.Null);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo("pera"));

            _logger.Verify(x => x.Info("Registracija uspesna za korisnika: pera"), Times.Once);
        }

        [Test]
        public void Registracija_DodavanjeNeuspesno_VracaFalseILogujeError()
        {
            var novi = new Korisnik("pera", "123", "Pera Peric", TipKorisnika.GlavniEnolog);

            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu("pera")).Returns(new Korisnik()); // ne postoji

            _korisniciRepo.Setup(x => x.DodajKorisnika(It.IsAny<Korisnik>())).Returns(new Korisnik()); 

            var (ok, korisnik) = _servis.Registracija(novi);

            Assert.That(ok, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Error("Registracija neuspesna - dodavanje korisnika nije uspelo: pera"), Times.Once);
        }

        [Test]
        public void Registracija_Izuzetak_LogujeErrorIVracaFalse()
        {
            var novi = new Korisnik("pera", "123", "Pera Peric", TipKorisnika.GlavniEnolog);

            _korisniciRepo.Setup(x => x.PronadjiKorisnikaPoKorisnickomImenu(It.IsAny<string>())).Throws(new Exception("Test exception"));

            var (ok, korisnik) = _servis.Registracija(novi);

            Assert.That(ok, Is.False);
            Assert.That(korisnik.KorisnickoIme, Is.EqualTo(string.Empty));

            _logger.Verify(x => x.Error("Greska tokom registracije korisnika: pera"), Times.Once);
        }

        #endregion
    }
}
