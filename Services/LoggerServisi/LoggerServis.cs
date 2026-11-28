using Domain.Enumeracije;
using Domain.Servisi;
using System;
using System.Globalization;
using System.IO;

namespace Services.LoggerServisi
{
    public class LoggerServis(string putanja = "log.txt") : ILoggerServis
    {
        private string _putanja = putanja;

        public bool Evidentiraj(TipEvidencije tip, string poruka)
        {
            try
            {
                string datum = DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
                using StreamWriter sw = new(_putanja, append: true);
                sw.Write($"[{tip}]: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)} - {poruka}\n");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Info(string poruka)
        {
            try
            {
                return Evidentiraj(TipEvidencije.INFO, poruka);
            }
            catch
            {
                return false;
            }
        }

        public bool Warning(string poruka)
        {
            try
            {
                return Evidentiraj(TipEvidencije.WARNING, poruka);
            }
            catch
            {
                return false;
            }
        }

        public bool Error(string poruka)
        {
            try
            {
                return Evidentiraj(TipEvidencije.ERROR, poruka);
            }
            catch
            {
                return false;
            }
        }
    }
}
