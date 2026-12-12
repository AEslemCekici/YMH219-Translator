namespace YMH219_Translator
{
    public class CeviriSonucu
    {
        public bool Basarili { get; init; }
        public string CevrilenMetin { get; init; } = "";
        public double EslesmeOrani { get; init; }
        public string HataMesaji { get; init; } = "";

        public static CeviriSonucu Basari(string metin, double oran) =>
            new() { Basarili = true, CevrilenMetin = metin, EslesmeOrani = oran };

        public static CeviriSonucu Hata(string mesaj) =>
            new() { Basarili = false, HataMesaji = mesaj };
    }
}