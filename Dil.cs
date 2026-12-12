namespace YMH219_Translator
{
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        public override string ToString() => Ad;
    }

    public static class Diller
    {
        public static readonly List<Dil> Liste = new()
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("pt", "Portekizce"),
            new Dil("nl", "Felemenkçe"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("ja", "Japonca"),
            new Dil("ko", "Korece"),
            new Dil("zh-CN", "Çince")
        };

        public static Dil? KodaGoreBul(string kod) => Liste.FirstOrDefault(d => d.Kod == kod);
    }
}