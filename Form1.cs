using System.Drawing.Drawing2D;
using System.Text;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _servis = new();
        private readonly CeviriGecmisi _gecmis = new();
        private MetinOkuyucu? _okuyucu;

        private static readonly Color Vurgu = Color.FromArgb(79, 70, 229);
        private static readonly Color KartKenar = Color.FromArgb(226, 232, 240);

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            Load += Form1_Load;
            Paint += Form1_Paint;
            FormClosing += Form1_FormClosing;

            btnCevir.Click += btnCevir_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnDegistir.Click += btnDegistir_Click;
            btnKopyala.Click += btnKopyala_Click;
            btnSeslendir.Click += btnSeslendir_Click;
            btnGecmisKaydet.Click += btnGecmisKaydet_Click;
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            txtKaynak.KeyDown += txtKaynak_KeyDown;
            lvGecmis.DoubleClick += lvGecmis_DoubleClick;
        }

        // ---------------- Açılış / kapanış ----------------

        private void Form1_Load(object? sender, EventArgs e)
        {
            cmbKaynak.Items.AddRange(Diller.Liste.ToArray());
            cmbHedef.Items.AddRange(Diller.Liste.ToArray());
            cmbKaynak.SelectedIndex = 0;   // Türkçe
            cmbHedef.SelectedIndex = 1;    // İngilizce

            // Ekran ölçeğine göre form boyutu
            int sag = Controls.Cast<Control>().Max(c => c.Right) + Olcekle(30);
            int alt = lvGecmis.Bottom + Olcekle(45);
            ClientSize = new Size(sag, alt);

            // Yuvarlak değiştir düğmesi ve durum rozeti
            using (var yol = new GraphicsPath())
            {
                yol.AddEllipse(0, 0, btnDegistir.Width, btnDegistir.Height);
                btnDegistir.Region = new Region(yol);
            }
            using (GraphicsPath rozet = YuvarlakDortgen(lblDurum.ClientRectangle, lblDurum.Height / 2))
            {
                lblDurum.Region = new Region(rozet);
            }

            try
            {
                _okuyucu = new MetinOkuyucu();
                _okuyucu.OkumaBitti += Okuyucu_OkumaBitti;
            }
            catch (Exception)
            {
                _okuyucu = null;
                btnSeslendir.Enabled = false;
            }

            if (!_gecmis.Yukle())
                MessageBox.Show("Önceki çeviri geçmişi okunamadı. Yeni bir geçmiş başlatılacak.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            foreach (GecmisKaydi kayit in _gecmis.Kayitlar)
                lvGecmis.Items.Add(GecmisOgesiOlustur(kayit));

            KarakterSayaciniGuncelle();
            DurumGoster("Hazır", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85));
            txtKaynak.Select();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _okuyucu?.Dispose();
            _servis.Dispose();
        }

        // ---------------- Çeviri ----------------

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef)
                return;

            ArayuzuKilitle(true);
            DurumGoster("Çevriliyor...", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14));

            CeviriSonucu sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef);

            ArayuzuKilitle(false);

            if (!sonuc.Basarili)
            {
                DurumGoster("Hata", Color.FromArgb(254, 226, 226), Color.FromArgb(153, 27, 27));
                MessageBox.Show(sonuc.HataMesaji, "Çeviri yapılamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtSonuc.Text = sonuc.CevrilenMetin;
            DurumGoster($"Çevrildi · Eşleşme %{sonuc.EslesmeOrani * 100:0}",
                Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52));

            var kayit = new GecmisKaydi
            {
                Zaman = DateTime.Now,
                KaynakDil = kaynak.Ad,
                HedefDil = hedef.Ad,
                Metin = txtKaynak.Text.Trim(),
                Ceviri = sonuc.CevrilenMetin
            };
            lvGecmis.Items.Insert(0, GecmisOgesiOlustur(kayit));
            if (!_gecmis.Ekle(kayit))
                DurumGoster("Çevrildi · Geçmiş kaydedilemedi", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14));
        }

        private void ArayuzuKilitle(bool kilitli)
        {
            btnCevir.Enabled = !kilitli;
            btnDegistir.Enabled = !kilitli;
            cmbKaynak.Enabled = !kilitli;
            cmbHedef.Enabled = !kilitli;
            btnCevir.Text = kilitli ? "Çevriliyor..." : "Çevir";
            btnCevir.BackColor = kilitli ? Color.FromArgb(165, 160, 240) : Vurgu;
            UseWaitCursor = kilitli;
        }

        private void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
        {
            // Ctrl + Enter ile hızlı çeviri
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (btnCevir.Enabled)
                    btnCevir.PerformClick();
            }
        }

        private void txtKaynak_TextChanged(object? sender, EventArgs e)
        {
            KarakterSayaciniGuncelle();
        }

        private void KarakterSayaciniGuncelle()
        {
            int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text.Trim());
            lblKarakter.Text = $"{bayt} / {CeviriServisi.AzamiBayt} bayt";
            lblKarakter.ForeColor = bayt > CeviriServisi.AzamiBayt
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(100, 116, 139);
        }

        // ---------------- Düğmeler ----------------

        private void btnDegistir_Click(object? sender, EventArgs e)
        {
            int eskiKaynak = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = eskiKaynak;

            if (txtSonuc.Text.Length > 0)
                (txtKaynak.Text, txtSonuc.Text) = (txtSonuc.Text, txtKaynak.Text);
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtSonuc.Clear();
            _okuyucu?.Durdur();
            DurumGoster("Hazır", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85));
            txtKaynak.Select();
        }

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSonuc.Text))
            {
                MessageBox.Show("Kopyalanacak bir çeviri yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Clipboard.SetText(txtSonuc.Text);
            DurumGoster("Panoya kopyalandı", Color.FromArgb(224, 231, 255), Vurgu);
        }

        private void btnSeslendir_Click(object? sender, EventArgs e)
        {
            if (_okuyucu == null)
                return;

            if (_okuyucu.Okuyor)
            {
                _okuyucu.Durdur();
                btnSeslendir.Text = "Sesli Oku";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSonuc.Text) || cmbHedef.SelectedItem is not Dil hedef)
            {
                MessageBox.Show("Önce bir çeviri yapın.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool sesVar = _okuyucu.Oku(txtSonuc.Text, hedef.Kod);
            btnSeslendir.Text = "Durdur";
            if (!sesVar)
                DurumGoster($"{hedef.Ad} ses paketi yok", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14));
        }

        private void Okuyucu_OkumaBitti(object? sender, EventArgs e)
        {
            if (IsDisposed)
                return;
            BeginInvoke(() => btnSeslendir.Text = "Sesli Oku");
        }

        // ---------------- Geçmiş ----------------

        private static ListViewItem GecmisOgesiOlustur(GecmisKaydi kayit)
        {
            var oge = new ListViewItem(kayit.Zaman.ToString("HH:mm"));
            oge.SubItems.Add($"{kayit.KaynakDil} → {kayit.HedefDil}");
            oge.SubItems.Add(kayit.Metin);
            oge.SubItems.Add(kayit.Ceviri);
            oge.Tag = kayit;
            oge.ToolTipText = kayit.Zaman.ToString("dd.MM.yyyy HH:mm");
            return oge;
        }

        private void lvGecmis_DoubleClick(object? sender, EventArgs e)
        {
            // Geçmişten bir kayda çift tıklayınca kutulara geri getir
            if (lvGecmis.SelectedItems.Count == 0 || lvGecmis.SelectedItems[0].Tag is not GecmisKaydi kayit)
                return;

            Dil? kaynak = Diller.Liste.FirstOrDefault(d => d.Ad == kayit.KaynakDil);
            Dil? hedef = Diller.Liste.FirstOrDefault(d => d.Ad == kayit.HedefDil);
            if (kaynak != null) cmbKaynak.SelectedItem = kaynak;
            if (hedef != null) cmbHedef.SelectedItem = hedef;
            txtKaynak.Text = kayit.Metin;
            txtSonuc.Text = kayit.Ceviri;
        }

        private void btnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = "ceviri-gecmisi.txt",
                Title = "Çeviri geçmişini kaydet"
            };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _gecmis.TxtOlarakDisaAktar(dialog.FileName);
                DurumGoster("Geçmiş dosyaya kaydedildi", Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Kayitlar.Count == 0)
                return;

            if (MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _gecmis.Temizle();
            lvGecmis.Items.Clear();
            DurumGoster("Geçmiş silindi", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85));
        }

        // ---------------- Görünüm ----------------

        private void DurumGoster(string metin, Color arka, Color yazi)
        {
            lblDurum.Text = metin;
            lblDurum.BackColor = arka;
            lblDurum.ForeColor = yazi;
        }

        private int Olcekle(int deger) => (int)Math.Round(deger * AutoScaleFactor.Width);

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int bosluk = Olcekle(20);

            Rectangle sol = Birlesim(bosluk, lblKaynak, cmbKaynak, txtKaynak, lblKarakter);
            Rectangle sagKart = Birlesim(bosluk, lblHedef, cmbHedef, txtSonuc, btnKopyala, btnSeslendir);
            int ust = Math.Min(sol.Top, sagKart.Top);
            int alt = Math.Max(sol.Bottom, sagKart.Bottom);
            sol = Rectangle.FromLTRB(sol.Left, ust, sol.Right, alt);
            sagKart = Rectangle.FromLTRB(sagKart.Left, ust, sagKart.Right, alt);

            KartCiz(g, sol);
            KartCiz(g, sagKart);
            KartCiz(g, Birlesim(bosluk, lblGecmis, btnGecmisKaydet, btnGecmisTemizle, lvGecmis));

            // Başlığın altındaki vurgu çizgisi
            using var vurguFirca = new SolidBrush(Vurgu);
            g.FillRectangle(vurguFirca, lblBaslik.Left + Olcekle(4), lblAltBaslik.Bottom + Olcekle(4), Olcekle(60), Olcekle(4));
        }

        private static Rectangle Birlesim(int bosluk, params Control[] kontroller)
        {
            Rectangle alan = kontroller[0].Bounds;
            foreach (Control c in kontroller)
                alan = Rectangle.Union(alan, c.Bounds);
            alan.Inflate(bosluk, bosluk);
            return alan;
        }

        private static void KartCiz(Graphics g, Rectangle alan)
        {
            int yaricap = 14;

            Rectangle golge = alan;
            golge.Offset(0, 3);
            using (GraphicsPath golgeYolu = YuvarlakDortgen(golge, yaricap))
            using (var golgeFirca = new SolidBrush(Color.FromArgb(22, 15, 23, 42)))
                g.FillPath(golgeFirca, golgeYolu);

            using GraphicsPath yol = YuvarlakDortgen(alan, yaricap);
            g.FillPath(Brushes.White, yol);
            using var kalem = new Pen(KartKenar);
            g.DrawPath(kalem, yol);
        }

        private static GraphicsPath YuvarlakDortgen(Rectangle r, int yaricap)
        {
            int cap = yaricap * 2;
            var yol = new GraphicsPath();
            yol.AddArc(r.Left, r.Top, cap, cap, 180, 90);
            yol.AddArc(r.Right - cap, r.Top, cap, cap, 270, 90);
            yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(r.Left, r.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }
}