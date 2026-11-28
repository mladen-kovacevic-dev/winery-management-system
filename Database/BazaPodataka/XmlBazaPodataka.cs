using Domain.BazaPodataka;
using System.IO;
using System.Xml.Serialization;

namespace Database.BazaPodataka
{
    public class XmlBazaPodataka : IBazaPodataka
    {
        private readonly string putanjaDoFajla;

        public TabeleBazaPodataka Tabele { get; set; }

        public XmlBazaPodataka(string putanja)
        {
            putanjaDoFajla = putanja;
            Tabele = UcitajIliKreirajPrazno();
        }

        public bool SacuvajPromene()
        {
            try
            {
                var folder = Path.GetDirectoryName(putanjaDoFajla);
                if (folder != null && folder != string.Empty && !Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                using FileStream fs = new FileStream(putanjaDoFajla, FileMode.Create);
                XmlSerializer serializer = new XmlSerializer(typeof(TabeleBazaPodataka));
                serializer.Serialize(fs, Tabele);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private TabeleBazaPodataka UcitajIliKreirajPrazno()
        {
            try
            {
                if (!File.Exists(putanjaDoFajla))
                    return new TabeleBazaPodataka();

                using FileStream fs = new FileStream(putanjaDoFajla, FileMode.Open);
                XmlSerializer serializer = new XmlSerializer(typeof(TabeleBazaPodataka));

                if (serializer.Deserialize(fs) is not TabeleBazaPodataka ucitano)
                    return new TabeleBazaPodataka();

                return ucitano;
            }
            catch
            {
                return new TabeleBazaPodataka();
            }
        }
    }
}