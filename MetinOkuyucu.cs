using System.Speech.Synthesis;

namespace YMH219_Translator
{
    public class MetinOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer _sentezleyici = new();

        public event EventHandler? OkumaBitti;

        public bool Okuyor => _sentezleyici.State == SynthesizerState.Speaking;

        public MetinOkuyucu()
        {
            _sentezleyici.SetOutputToDefaultAudioDevice();
            _sentezleyici.SpeakCompleted += (s, e) => OkumaBitti?.Invoke(this, EventArgs.Empty);
        }

        public bool Oku(string metin, string dilKodu)
        {
            _sentezleyici.SpeakAsyncCancelAll();
            bool sesBulundu = SesSec(dilKodu);
            _sentezleyici.SpeakAsync(metin);
            return sesBulundu;
        }

        private bool SesSec(string dilKodu)
        {
            string anaDil = dilKodu.Split('-')[0];
            foreach (InstalledVoice ses in _sentezleyici.GetInstalledVoices())
            {
                if (ses.Enabled && ses.VoiceInfo.Culture.TwoLetterISOLanguageName == anaDil)
                {
                    _sentezleyici.SelectVoice(ses.VoiceInfo.Name);
                    return true;
                }
            }
            return false;
        }

        public void Durdur()
        {
            _sentezleyici.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            _sentezleyici.Dispose();
        }
    }
}