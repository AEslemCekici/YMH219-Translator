using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_Translator
{
    public class GecmisKaydi
    {
        public DateTime Zaman { get; set; }
        public string KaynakDil { get; set; } = "";
        public string HedefDil { get; set; } = "";
        public string Metin { get; set; } = "";
        public string Ceviri { get; set; } = "";
    }

    public class CeviriGecmisi
    {
        private readonly List<GecmisKaydi> _kayitlar = new();
        private readonly string _dosyaYolu;

        public IReadOnlyList<GecmisKaydi> Kayitlar => _kayitlar;

        public CeviriGecmisi()
        {
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-Translator");
            Directory.CreateDirectory(klasor);
            _dosyaYolu = Path.Combine(klasor, "gecmis.json");
        }

        public bool Yukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                    return true;

                List<GecmisKaydi>? liste = JsonSerializer.Deserialize<List<GecmisKaydi>>(File.ReadAllText(_dosyaYolu));
                _kayitlar.Clear();
                if (liste != null)
                    _kayitlar.AddRange(liste);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public bool Ekle(GecmisKaydi kayit)
        {
            _kayitlar.Insert(0, kayit);
            return Kaydet();
        }

        public bool Temizle()
        {
            _kayitlar.Clear();
            return Kaydet();
        }

        private bool Kaydet()
        {
            try
            {
                var secenekler = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                File.WriteAllText(_dosyaYolu, JsonSerializer.Serialize(_kayitlar, secenekler));
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public void TxtOlarakDisaAktar(string yol)
        {
            var sb = new StringBuilder();
            sb.AppendLine("YMH219 Translator - Çeviri Geçmişi");
            sb.AppendLine("Oluşturulma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine(new string('-', 50));

            foreach (GecmisKaydi kayit in _kayitlar)
            {
                sb.AppendLine($"[{kayit.Zaman:dd.MM.yyyy HH:mm}] {kayit.KaynakDil} → {kayit.HedefDil}");
                sb.AppendLine("Metin : " + kayit.Metin);
                sb.AppendLine("Çeviri: " + kayit.Ceviri);
                sb.AppendLine();
            }

            File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(true));
        }
    }
}