using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.ProdajaServisi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests.Services.ProdajaServisi
{
    [TestFixture]
    public class ProdajaServisTests
    {
        private Mock<IProizvodnjaVinaServis> _proizvodnjaVinaServis;
        private Mock<IPakovanjeServis> _pakovanjeServis;
        private Mock<IVinaRepozitorijum> _vinaRepo;
        private Mock<IFaktureRepozitorijum> _faktureRepo;
        private Mock<ILoggerServis> _logger;

        private ProdajaServis _servis;

        public ProdajaServisTests()
        {
            _proizvodnjaVinaServis = new Mock<IProizvodnjaVinaServis>();
            _pakovanjeServis = new Mock<IPakovanjeServis>();
            _vinaRepo = new Mock<IVinaRepozitorijum>();
            _faktureRepo = new Mock<IFaktureRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _servis = new ProdajaServis(_proizvodnjaVinaServis.Object, _pakovanjeServis.Object, _vinaRepo.Object, _faktureRepo.Object, _logger.Object);
        }

        [SetUp]
        public void Setup()
        {
            _proizvodnjaVinaServis = new Mock<IProizvodnjaVinaServis>();
            _pakovanjeServis = new Mock<IPakovanjeServis>();
            _vinaRepo = new Mock<IVinaRepozitorijum>();
            _faktureRepo = new Mock<IFaktureRepozitorijum>();
            _logger = new Mock<ILoggerServis>();

            _servis = new ProdajaServis(_proizvodnjaVinaServis.Object, _pakovanjeServis.Object, _vinaRepo.Object, _faktureRepo.Object, _logger.Object);
        }

        #region ProdajVino Tests

        [Test]
        public void ProdajVino_NevalidanUlaz_VracaFalseIPoruku()
        {
            var (ok, poruka) = _servis.ProdajVino("", KategorijaVina.StolnoVino, 0, 0, "", Guid.Empty, TipProdaje.DiskontPica, NacinPlacanja.Gotovina);

            Assert.That(ok, Is.False);
            Assert.That(poruka, Is.Not.Empty);
        }

        [Test]
        public void ProdajVino_NeuspesnoPrikupljanjeStavki_VracaFalseIPoruku()
        {
            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu( It.IsAny<string>(), It.IsAny<KategorijaVina>(), It.IsAny<int>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<Guid>())).Returns((false, new Paleta()));

            _proizvodnjaVinaServis.Setup(x => x.ZapocniFermentaciju(It.IsAny<string>(), It.IsAny<KategorijaVina>(), It.IsAny<int>(), It.IsAny<double>())).Returns(false);

            var (ok, poruka) = _servis.ProdajVino("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", Guid.NewGuid(), TipProdaje.DiskontPica, NacinPlacanja.Gotovina);

            Assert.That(ok, Is.False);
            Assert.That(poruka, Is.EqualTo("Nema dovoljno vina, a proizvodnja nije uspela."));
        }

        [Test]
        public void ProdajVino_FakturaNijeSacuvana_VracaFalse()
        {
            Guid podrumId = Guid.NewGuid();
            Guid vinoId = Guid.NewGuid();

            var paleta = new Paleta("PAL-1", "Beograd", podrumId, new List<Guid> { vinoId }, StatusPalete.Otpremljena);

            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu("Merlo", KategorijaVina.StolnoVino, It.IsAny<int>(), 0.75, "Beograd", podrumId)).Returns((true, paleta));

            _vinaRepo.Setup(x => x.PronadjiVinoPoId(vinoId)).Returns(new Vino("Merlo", KategorijaVina.StolnoVino, 0.75, "VN-2025-1", Guid.NewGuid(), DateTime.Now, 1000));

            _faktureRepo.Setup(x => x.DodajFakturu(It.IsAny<Faktura>())).Returns((Faktura)null!);

            var (ok, poruka) = _servis.ProdajVino("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd",  podrumId, TipProdaje.DiskontPica, NacinPlacanja.Gotovina);

            Assert.That(ok, Is.False);
            Assert.That(poruka, Is.EqualTo("Greska: faktura nije sacuvana."));
            _logger.Verify(x => x.Error("Prodaja: neuspesno - faktura nije sacuvana."), Times.Once);
        }


        [Test]
        public void ProdajVino_Uspesno_VracaTrueIPoruku()
        {
            Guid podrumId = Guid.NewGuid();
            Guid vinoId = Guid.NewGuid();

            var paleta = new Paleta("PAL-1", "Beograd", podrumId, new List<Guid> { vinoId }, StatusPalete.Otpremljena);

            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu("Merlo", KategorijaVina.StolnoVino, It.IsAny<int>(), 0.75, "Beograd", podrumId)).Returns((true, paleta));

            _vinaRepo.Setup(x => x.PronadjiVinoPoId(vinoId)).Returns(new Vino("Merlo", KategorijaVina.StolnoVino, 0.75, "VN-2025-1", Guid.NewGuid(), DateTime.Now, 1000));

            var sacuvanaFaktura = new Faktura();
            sacuvanaFaktura.Id = Guid.NewGuid();

            _faktureRepo.Setup(x => x.DodajFakturu(It.IsAny<Faktura>())).Returns(sacuvanaFaktura);

            var (ok, poruka) = _servis.ProdajVino("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", podrumId, TipProdaje.DiskontPica, NacinPlacanja.Gotovina);

            Assert.That(ok, Is.True);
            Assert.That(poruka, Does.Contain("Prodaja uspesna"));
            Assert.That(poruka, Does.Contain(sacuvanaFaktura.Id.ToString()));
        }

        [Test]
        public void ProdajVino_Izuzetak_LogujeErrorIVracaFalse()
        {
            _faktureRepo.Setup(x => x.DodajFakturu(It.IsAny<Faktura>())).Throws(new Exception("Test exception"));

            Guid podrumId = Guid.NewGuid();
            Guid vinoId = Guid.NewGuid();
            var paleta = new Paleta("PAL-1", "Beograd", podrumId, new List<Guid> { vinoId }, StatusPalete.Otpremljena);

            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu("Merlo", KategorijaVina.StolnoVino, It.IsAny<int>(), 0.75, "Beograd", podrumId)).Returns((true, paleta));

            _vinaRepo.Setup(x => x.PronadjiVinoPoId(vinoId)).Returns(new Vino("Merlo", KategorijaVina.StolnoVino, 0.75, "VN-2025-1", Guid.NewGuid(), DateTime.Now, 1000));

            var (ok, poruka) = _servis.ProdajVino("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", podrumId, TipProdaje.DiskontPica, NacinPlacanja.Gotovina);

            Assert.That(ok, Is.False);
            Assert.That(poruka, Is.EqualTo("Greska tokom prodaje."));
            _logger.Verify(x => x.Error("Prodaja: greska tokom prodaje."), Times.Once);
        }

        #endregion

        #region PregledKataloga Tests

        [Test]
        public void PregledKataloga_Uspesno_VracaVina()
        {
            _vinaRepo.Setup(x => x.SvaVina()).Returns(new List<Vino> { new Vino() });

            var rezultat = _servis.PregledKataloga().ToList();

            Assert.That(rezultat.Count, Is.EqualTo(1));
            _logger.Verify(x => x.Info("Prodaja: pregled kataloga."), Times.Once);
        }

        [Test]
        public void PregledKataloga_Izuzetak_LogujeErrorIVracaPraznuListu()
        {
            _vinaRepo.Setup(x => x.SvaVina()).Throws(new Exception("Test exception"));

            var rezultat = _servis.PregledKataloga();

            Assert.That(rezultat, Is.Empty);
            _logger.Verify(x => x.Error("Prodaja: greska pri pregledu kataloga."), Times.Once);
        }

        #endregion

        #region PregledSvihFaktura Tests

        [Test]
        public void PregledSvihFaktura_Uspesno_VracaFakture()
        {
            _faktureRepo.Setup(x => x.SveFakture()).Returns(new List<Faktura> { new Faktura() });

            var rezultat = _servis.PregledSvihFaktura().ToList();

            Assert.That(rezultat.Count, Is.EqualTo(1));
            _logger.Verify(x => x.Info(It.Is<string>(msg => msg.Contains("pregled faktura"))), Times.Once);
        }


        [Test]
        public void PregledSvihFaktura_Izuzetak_LogujeErrorIVracaPraznuListu()
        {
            _faktureRepo.Setup(x => x.SveFakture()).Throws(new Exception("Test exception"));

            var rezultat = _servis.PregledSvihFaktura();

            Assert.That(rezultat, Is.Empty);
            _logger.Verify(x => x.Error("Prodaja: greska pri pregledu faktura."), Times.Once);
        }

        #endregion

        #region PrikupiStavkeFakture Tests

        [Test]
        public void PrikupiStavkeFakture_PakovanjeNeUspe_ProizvodnjaNull_VracaFalseIPoruku()
        {
            var servisBezProizvodnje = new ProdajaServis(null!, _pakovanjeServis.Object, _vinaRepo.Object, _faktureRepo.Object, _logger.Object);

            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu( It.IsAny<string>(), It.IsAny<KategorijaVina>(), It.IsAny<int>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<Guid>())).Returns((false, new Paleta()));

            var (ok, poruka, stavke, ukupan) = servisBezProizvodnje.PrikupiStavkeFakture("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", Guid.NewGuid());

            Assert.That(ok, Is.False);
            Assert.That(poruka, Is.EqualTo("Nema dovoljno vina na stanju (proizvodnja nije dostupna)."));
            Assert.That(stavke, Is.Empty);
            Assert.That(ukupan, Is.EqualTo(0));
        }

        [Test]
        public void PrikupiStavkeFakture_PaletaPrazna_VracaFalse()
        {
            var paleta = new Paleta(); 
            paleta.Sifra = "";

            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu(It.IsAny<string>(), It.IsAny<KategorijaVina>(), It.IsAny<int>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<Guid>())).Returns((true, paleta));

            var (ok, poruka, stavke, ukupan) = _servis.PrikupiStavkeFakture("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", Guid.NewGuid());

            Assert.That(ok, Is.False);
            Assert.That(poruka, Is.EqualTo("Greska: nije obezbedjena validna paleta."));
            Assert.That(stavke, Is.Empty);
            Assert.That(ukupan, Is.EqualTo(0));
        }

        [Test]
        public void PrikupiStavkeFakture_PaletaBezVinaIds_VracaFalse()
        {
            var paleta = new Paleta("PAL-1", "Beograd", Guid.NewGuid(), new List<Guid>(), StatusPalete.Otpremljena);

            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu(It.IsAny<string>(), It.IsAny<KategorijaVina>(), It.IsAny<int>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<Guid>())).Returns((true, paleta));

            var (ok, poruka, stavke, ukupan) = _servis.PrikupiStavkeFakture("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", Guid.NewGuid());

            Assert.That(ok, Is.False);
            Assert.That(poruka, Is.EqualTo("Greska: poslata paleta je prazna."));
            Assert.That(stavke, Is.Empty);
            Assert.That(ukupan, Is.EqualTo(0));
        }

        [Test]
        public void PrikupiStavkeFakture_Uspesno_VracaStavkeIUkupanIznos()
        {
            Guid podrumId = Guid.NewGuid();
            Guid vinoId = Guid.NewGuid();

            var paleta = new Paleta("PAL-1", "Beograd", podrumId, new List<Guid> { vinoId }, StatusPalete.Otpremljena);

            _pakovanjeServis.Setup(x => x.PosaljiPrvuDostupnuUpakovanuPaletu("Merlo", KategorijaVina.StolnoVino, It.IsAny<int>(), 0.75, "Beograd", podrumId)).Returns((true, paleta));

            _vinaRepo.Setup(x => x.PronadjiVinoPoId(vinoId)).Returns(new Vino("Merlo", KategorijaVina.StolnoVino, 0.75, "VN-2025-1", Guid.NewGuid(), DateTime.Now, 1000));

            var (ok, poruka, stavke, ukupan) = _servis.PrikupiStavkeFakture("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", podrumId);

            Assert.That(ok, Is.True);
            Assert.That(poruka, Is.EqualTo(""));
            Assert.That(stavke.Count, Is.EqualTo(1));
            Assert.That(ukupan, Is.EqualTo(1000));
        }

        #endregion

        [TearDown]
        public void TearDown()
        {
            _proizvodnjaVinaServis = null!;
            _pakovanjeServis = null!;
            _vinaRepo = null!;
            _faktureRepo = null!;
            _logger = null!;
            _servis = null!;
        }
    }
}
