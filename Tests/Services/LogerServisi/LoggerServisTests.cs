using Domain.Enumeracije;
using NUnit.Framework;
using Services.LoggerServisi;
using System;
using System.IO;

namespace Tests.Services.LoggerServisi
{
    [TestFixture]
    public class LoggerServisTests
    {
        private string _putanja = null!;
        private LoggerServis _logger = null!;

        [SetUp]
        public void Setup()
        {
            _putanja = Path.Combine(Path.GetTempPath(), "logger_test_" + Guid.NewGuid() + ".txt");

            _logger = new LoggerServis(_putanja);
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_putanja))
                File.Delete(_putanja);
        }

        [Test]
        public void Evidentiraj_Info_UspesnoUpisujeULogFajl()
        {
            bool rezultat = _logger.Evidentiraj(TipEvidencije.INFO, "Test poruka");

            Assert.That(rezultat, Is.True);
            Assert.That(File.Exists(_putanja), Is.True);

            string sadrzaj = File.ReadAllText(_putanja);
            Assert.That(sadrzaj, Does.Contain("[INFO]"));
            Assert.That(sadrzaj, Does.Contain("Test poruka"));
        }

        [Test]
        public void Info_UspesnoPozivaEvidentiraj()
        {
            bool rezultat = _logger.Info("Info poruka");

            Assert.That(rezultat, Is.True);

            string sadrzaj = File.ReadAllText(_putanja);
            Assert.That(sadrzaj, Does.Contain("[INFO]"));
            Assert.That(sadrzaj, Does.Contain("Info poruka"));
        }

        [Test]
        public void Warning_UspesnoPozivaEvidentiraj()
        {
            bool rezultat = _logger.Warning("Warning poruka");

            Assert.That(rezultat, Is.True);

            string sadrzaj = File.ReadAllText(_putanja);
            Assert.That(sadrzaj, Does.Contain("[WARNING]"));
            Assert.That(sadrzaj, Does.Contain("Warning poruka"));
        }

        [Test]
        public void Error_UspesnoPozivaEvidentiraj()
        {
            bool rezultat = _logger.Error("Error poruka");

            Assert.That(rezultat, Is.True);

            string sadrzaj = File.ReadAllText(_putanja);
            Assert.That(sadrzaj, Does.Contain("[ERROR]"));
            Assert.That(sadrzaj, Does.Contain("Error poruka"));
        }

        [Test]
        public void Evidentiraj_NullPoruka_NePucaIVracaTrue()
        {
            bool rezultat = _logger.Evidentiraj(TipEvidencije.INFO, null!);

            Assert.That(rezultat, Is.True);

            string sadrzaj = File.ReadAllText(_putanja);
            Assert.That(sadrzaj, Does.Contain("[INFO]"));
        }

        [Test]
        public void Evidentiraj_NevalidnaPutanja_VracaFalse()
        {
            var logger = new LoggerServis("?:\\nevalidna_putanja.txt");

            bool rezultat = logger.Info("Test");

            Assert.That(rezultat, Is.False);
        }
    }
}
