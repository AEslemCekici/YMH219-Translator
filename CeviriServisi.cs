using System.Net;
using System.Text;
using System.Text.Json;

namespace YMH219_Translator
{
    public class CeviriServisi : IDisposable
    {
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";
        public const int AzamiBayt = 500;
        private readonly HttpClient _istemci;

        public CeviriServisi()
        {
            _istemci = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            _istemci.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        }

        public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return CeviriSonucu.Hata("Lütfen çevrilecek bir metin yazın.");

            if (kaynak.Kod == hedef.Kod)
                return CeviriSonucu.Hata("Kaynak ve hedef dil aynı olamaz.");

            metin = metin.Trim();
            if (Encoding.UTF8.GetByteCount(metin) > AzamiBayt)
                return CeviriSonucu.Hata("Metin çok uzun. Servis tek seferde en fazla 500 bayt kabul ediyor; metni kısaltın.");

            string adres = ApiAdresi
                + "?q=" + Uri.EscapeDataString(metin)
                + "&langpair=" + Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod);

            try
            {
                using HttpResponseMessage cevap = await _istemci.GetAsync(adres);
                if (!cevap.IsSuccessStatusCode)
                    return CeviriSonucu.Hata($"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}). Lütfen daha sonra tekrar deneyin.");

                string json = await cevap.Content.ReadAsStringAsync();
                return CevabiCozumle(json);
            }
            catch (HttpRequestException)
            {
                return CeviriSonucu.Hata("İnternet bağlantısı yok veya çeviri servisine ulaşılamıyor. Bağlantınızı kontrol edip tekrar deneyin.");
            }
            catch (TaskCanceledException)
            {
                return CeviriSonucu.Hata("Çeviri servisi zamanında yanıt vermedi (15 sn). Lütfen tekrar deneyin.");
            }
            catch (JsonException)
            {
                return CeviriSonucu.Hata("Servisten gelen cevap okunamadı.");
            }
        }

        private static CeviriSonucu CevabiCozumle(string json)
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            if (kok.TryGetProperty("quotaFinished", out JsonElement kota) && kota.ValueKind == JsonValueKind.True)
                return CeviriSonucu.Hata("Günlük ücretsiz çeviri kotası doldu. Daha sonra tekrar deneyin.");

            int durum = 200;
            if (kok.TryGetProperty("responseStatus", out JsonElement durumOgesi))
            {
                if (durumOgesi.ValueKind == JsonValueKind.Number)
                    durum = durumOgesi.GetInt32();
                else if (durumOgesi.ValueKind == JsonValueKind.String)
                    int.TryParse(durumOgesi.GetString(), out durum);
            }

            if (durum != 200)
            {
                string ayrinti = "";
                if (kok.TryGetProperty("responseDetails", out JsonElement detay) && detay.ValueKind == JsonValueKind.String)
                    ayrinti = detay.GetString() ?? "";
                return CeviriSonucu.Hata($"Servis çeviriyi yapamadı (kod {durum}). {ayrinti}".Trim());
            }

            if (!kok.TryGetProperty("responseData", out JsonElement veri) ||
                !veri.TryGetProperty("translatedText", out JsonElement metinOgesi))
                return CeviriSonucu.Hata("Servisten çeviri alınamadı.");

            string ceviri = WebUtility.HtmlDecode(metinOgesi.GetString() ?? "");
            if (string.IsNullOrWhiteSpace(ceviri))
                return CeviriSonucu.Hata("Servis boş bir çeviri döndürdü.");

            double oran = 0;
            if (veri.TryGetProperty("match", out JsonElement eslesme) && eslesme.ValueKind == JsonValueKind.Number)
                oran = eslesme.GetDouble();

            return CeviriSonucu.Basari(ceviri, oran);
        }

        public void Dispose()
        {
            _istemci.Dispose();
        }
    }
}