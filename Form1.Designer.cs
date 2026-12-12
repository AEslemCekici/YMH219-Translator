namespace YMH219_Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblDurum = new Label();
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            txtKaynak = new TextBox();
            lblKarakter = new Label();
            btnDegistir = new Button();
            lblHedef = new Label();
            cmbHedef = new ComboBox();
            txtSonuc = new TextBox();
            btnKopyala = new Button();
            btnSeslendir = new Button();
            btnCevir = new Button();
            btnTemizle = new Button();
            lblGecmis = new Label();
            btnGecmisKaydet = new Button();
            btnGecmisTemizle = new Button();
            lvGecmis = new ListView();
            colSaat = new ColumnHeader();
            colDiller = new ColumnHeader();
            colMetin = new ColumnHeader();
            colCeviri = new ColumnHeader();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 27, 75);
            lblBaslik.Location = new Point(28, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(600, 45);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Çok Dilli Sözlük ve Çeviri";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.BackColor = Color.Transparent;
            lblAltBaslik.Font = new Font("Segoe UI", 10F);
            lblAltBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBaslik.Location = new Point(32, 64);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(600, 25);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "MyMemory çeviri servisi ile metinlerinizi anında çevirin";
            // 
            // lblDurum
            // 
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurum.Location = new Point(770, 30);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(200, 32);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKaynak
            // 
            lblKaynak.BackColor = Color.White;
            lblKaynak.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKaynak.ForeColor = Color.FromArgb(79, 70, 229);
            lblKaynak.Location = new Point(50, 124);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(200, 23);
            lblKaynak.TabIndex = 3;
            lblKaynak.Text = "KAYNAK DİL";
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FlatStyle = FlatStyle.Flat;
            cmbKaynak.Font = new Font("Segoe UI", 10.5F);
            cmbKaynak.Location = new Point(50, 150);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(410, 32);
            cmbKaynak.TabIndex = 4;
            // 
            // txtKaynak
            // 
            txtKaynak.BackColor = Color.FromArgb(248, 250, 252);
            txtKaynak.BorderStyle = BorderStyle.FixedSingle;
            txtKaynak.Font = new Font("Segoe UI", 11F);
            txtKaynak.Location = new Point(50, 195);
            txtKaynak.MaxLength = 500;
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.PlaceholderText = "Çevrilecek metni buraya yazın...";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(410, 170);
            txtKaynak.TabIndex = 5;
            // 
            // lblKarakter
            // 
            lblKarakter.BackColor = Color.White;
            lblKarakter.Font = new Font("Segoe UI", 9F);
            lblKarakter.ForeColor = Color.FromArgb(100, 116, 139);
            lblKarakter.Location = new Point(330, 374);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Size = new Size(130, 23);
            lblKarakter.TabIndex = 6;
            lblKarakter.Text = "0 / 500";
            lblKarakter.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnDegistir
            // 
            btnDegistir.BackColor = Color.FromArgb(79, 70, 229);
            btnDegistir.Cursor = Cursors.Hand;
            btnDegistir.FlatAppearance.BorderSize = 0;
            btnDegistir.FlatStyle = FlatStyle.Flat;
            btnDegistir.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDegistir.ForeColor = Color.White;
            btnDegistir.Location = new Point(478, 240);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(44, 44);
            btnDegistir.TabIndex = 7;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = false;
            // 
            // lblHedef
            // 
            lblHedef.BackColor = Color.White;
            lblHedef.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHedef.ForeColor = Color.FromArgb(79, 70, 229);
            lblHedef.Location = new Point(540, 124);
            lblHedef.Name = "lblHedef";
            lblHedef.Size = new Size(200, 23);
            lblHedef.TabIndex = 8;
            lblHedef.Text = "HEDEF DİL";
            // 
            // cmbHedef
            // 
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.FlatStyle = FlatStyle.Flat;
            cmbHedef.Font = new Font("Segoe UI", 10.5F);
            cmbHedef.Location = new Point(540, 150);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(410, 32);
            cmbHedef.TabIndex = 9;
            // 
            // txtSonuc
            // 
            txtSonuc.BackColor = Color.FromArgb(238, 242, 255);
            txtSonuc.BorderStyle = BorderStyle.FixedSingle;
            txtSonuc.Font = new Font("Segoe UI", 11F);
            txtSonuc.Location = new Point(540, 195);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.PlaceholderText = "Çeviri burada görünecek";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(410, 170);
            txtSonuc.TabIndex = 10;
            // 
            // btnKopyala
            // 
            btnKopyala.BackColor = Color.White;
            btnKopyala.Cursor = Cursors.Hand;
            btnKopyala.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnKopyala.FlatStyle = FlatStyle.Flat;
            btnKopyala.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKopyala.ForeColor = Color.FromArgb(79, 70, 229);
            btnKopyala.Location = new Point(540, 372);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(100, 32);
            btnKopyala.TabIndex = 11;
            btnKopyala.Text = "Kopyala";
            btnKopyala.UseVisualStyleBackColor = false;
            // 
            // btnSeslendir
            // 
            btnSeslendir.BackColor = Color.White;
            btnSeslendir.Cursor = Cursors.Hand;
            btnSeslendir.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnSeslendir.FlatStyle = FlatStyle.Flat;
            btnSeslendir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSeslendir.ForeColor = Color.FromArgb(79, 70, 229);
            btnSeslendir.Location = new Point(650, 372);
            btnSeslendir.Name = "btnSeslendir";
            btnSeslendir.Size = new Size(110, 32);
            btnSeslendir.TabIndex = 12;
            btnSeslendir.Text = "Sesli Oku";
            btnSeslendir.UseVisualStyleBackColor = false;
            // 
            // btnCevir
            // 
            btnCevir.BackColor = Color.FromArgb(79, 70, 229);
            btnCevir.Cursor = Cursors.Hand;
            btnCevir.FlatAppearance.BorderSize = 0;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCevir.ForeColor = Color.White;
            btnCevir.Location = new Point(30, 438);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(220, 48);
            btnCevir.TabIndex = 13;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = false;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.White;
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.FromArgb(71, 85, 105);
            btnTemizle.Location = new Point(262, 438);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(140, 48);
            btnTemizle.TabIndex = 14;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            // 
            // lblGecmis
            // 
            lblGecmis.BackColor = Color.White;
            lblGecmis.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGecmis.ForeColor = Color.FromArgb(30, 27, 75);
            lblGecmis.Location = new Point(50, 520);
            lblGecmis.Name = "lblGecmis";
            lblGecmis.Size = new Size(300, 28);
            lblGecmis.TabIndex = 15;
            lblGecmis.Text = "Çeviri Geçmişi";
            // 
            // btnGecmisKaydet
            // 
            btnGecmisKaydet.BackColor = Color.FromArgb(79, 70, 229);
            btnGecmisKaydet.Cursor = Cursors.Hand;
            btnGecmisKaydet.FlatAppearance.BorderSize = 0;
            btnGecmisKaydet.FlatStyle = FlatStyle.Flat;
            btnGecmisKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGecmisKaydet.ForeColor = Color.White;
            btnGecmisKaydet.Location = new Point(690, 516);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(140, 34);
            btnGecmisKaydet.TabIndex = 16;
            btnGecmisKaydet.Text = "Dosyaya Kaydet";
            btnGecmisKaydet.UseVisualStyleBackColor = false;
            // 
            // btnGecmisTemizle
            // 
            btnGecmisTemizle.BackColor = Color.White;
            btnGecmisTemizle.Cursor = Cursors.Hand;
            btnGecmisTemizle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnGecmisTemizle.FlatStyle = FlatStyle.Flat;
            btnGecmisTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGecmisTemizle.ForeColor = Color.FromArgb(71, 85, 105);
            btnGecmisTemizle.Location = new Point(840, 516);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(110, 34);
            btnGecmisTemizle.TabIndex = 17;
            btnGecmisTemizle.Text = "Geçmişi Sil";
            btnGecmisTemizle.UseVisualStyleBackColor = false;
            // 
            // lvGecmis
            // 
            lvGecmis.BorderStyle = BorderStyle.None;
            lvGecmis.Columns.AddRange(new ColumnHeader[] { colSaat, colDiller, colMetin, colCeviri });
            lvGecmis.Font = new Font("Segoe UI", 9.5F);
            lvGecmis.FullRowSelect = true;
            lvGecmis.Location = new Point(50, 560);
            lvGecmis.MultiSelect = false;
            lvGecmis.Name = "lvGecmis";
            lvGecmis.Size = new Size(900, 140);
            lvGecmis.TabIndex = 18;
            lvGecmis.UseCompatibleStateImageBehavior = false;
            lvGecmis.View = View.Details;
            // 
            // colSaat
            // 
            colSaat.Text = "Saat";
            colSaat.Width = 80;
            // 
            // colDiller
            // 
            colDiller.Text = "Diller";
            colDiller.Width = 150;
            // 
            // colMetin
            // 
            colMetin.Text = "Metin";
            colMetin.Width = 330;
            // 
            // colCeviri
            // 
            colCeviri.Text = "Çeviri";
            colCeviri.Width = 330;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 730);
            Controls.Add(lvGecmis);
            Controls.Add(btnGecmisTemizle);
            Controls.Add(btnGecmisKaydet);
            Controls.Add(lblGecmis);
            Controls.Add(btnTemizle);
            Controls.Add(btnCevir);
            Controls.Add(btnSeslendir);
            Controls.Add(btnKopyala);
            Controls.Add(txtSonuc);
            Controls.Add(cmbHedef);
            Controls.Add(lblHedef);
            Controls.Add(btnDegistir);
            Controls.Add(lblKarakter);
            Controls.Add(txtKaynak);
            Controls.Add(cmbKaynak);
            Controls.Add(lblKaynak);
            Controls.Add(lblDurum);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Çok Dilli Çeviri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblDurum;
        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private TextBox txtKaynak;
        private Label lblKarakter;
        private Button btnDegistir;
        private Label lblHedef;
        private ComboBox cmbHedef;
        private TextBox txtSonuc;
        private Button btnKopyala;
        private Button btnSeslendir;
        private Button btnCevir;
        private Button btnTemizle;
        private Label lblGecmis;
        private Button btnGecmisKaydet;
        private Button btnGecmisTemizle;
        private ListView lvGecmis;
        private ColumnHeader colSaat;
        private ColumnHeader colDiller;
        private ColumnHeader colMetin;
        private ColumnHeader colCeviri;
    }
}