namespace Proje.KadinSiginmaEvi
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtAra = new TextBox();
            btnCikis = new Button();
            lstKayitlar = new ListView();
            pnlYonetici = new Panel();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnGorevliEkle = new Button();
            txtYeniSifre = new TextBox();
            txtYeniAd = new TextBox();
            btnYerlestir = new Button();
            cmbOda = new ComboBox();
            btnSil = new Button();
            btnEkle = new Button();
            numYas = new NumericUpDown();
            txtKod = new TextBox();
            pnlPersonel = new Panel();
            label8 = new Label();
            label7 = new Label();
            cmbIhtiyac = new ComboBox();
            btnTamamla = new Button();
            btnIhtıyacEkle = new Button();
            btnNotEkle = new Button();
            txtNot = new TextBox();
            pnlYonetici.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numYas).BeginInit();
            pnlPersonel.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 7);
            label1.Name = "label1";
            label1.Size = new Size(129, 23);
            label1.TabIndex = 0;
            label1.Text = "Ara (kod adı ile)";
            // 
            // txtAra
            // 
            txtAra.BackColor = Color.White;
            txtAra.Location = new Point(22, 33);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(281, 30);
            txtAra.TabIndex = 1;
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(166, 58, 58);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(878, 20);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(112, 34);
            btnCikis.TabIndex = 2;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // lstKayitlar
            // 
            lstKayitlar.BackColor = Color.White;
            lstKayitlar.Location = new Point(22, 69);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(967, 287);
            lstKayitlar.TabIndex = 3;
            lstKayitlar.UseCompatibleStateImageBehavior = false;
            lstKayitlar.DoubleClick += lstKayitlar_DoubleClick;
            // 
            // pnlYonetici
            // 
            pnlYonetici.BackColor = Color.White;
            pnlYonetici.Controls.Add(label6);
            pnlYonetici.Controls.Add(label5);
            pnlYonetici.Controls.Add(label4);
            pnlYonetici.Controls.Add(label3);
            pnlYonetici.Controls.Add(label2);
            pnlYonetici.Controls.Add(btnGorevliEkle);
            pnlYonetici.Controls.Add(txtYeniSifre);
            pnlYonetici.Controls.Add(txtYeniAd);
            pnlYonetici.Controls.Add(btnYerlestir);
            pnlYonetici.Controls.Add(cmbOda);
            pnlYonetici.Controls.Add(btnSil);
            pnlYonetici.Controls.Add(btnEkle);
            pnlYonetici.Controls.Add(numYas);
            pnlYonetici.Controls.Add(txtKod);
            pnlYonetici.Location = new Point(22, 380);
            pnlYonetici.Name = "pnlYonetici";
            pnlYonetici.Size = new Size(968, 230);
            pnlYonetici.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(0, 65);
            label6.Name = "label6";
            label6.Size = new Size(42, 23);
            label6.TabIndex = 33;
            label6.Text = "Oda";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 5);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 32;
            label5.Text = "Kod Adı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(190, 5);
            label4.Name = "label4";
            label4.Size = new Size(34, 23);
            label4.TabIndex = 31;
            label4.Text = "Yaş";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 125);
            label3.Name = "label3";
            label3.Size = new Size(140, 23);
            label3.TabIndex = 30;
            label3.Text = "Yeni Personel Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(190, 125);
            label2.Name = "label2";
            label2.Size = new Size(43, 23);
            label2.TabIndex = 29;
            label2.Text = "Şifre";
            // 
            // btnGorevliEkle
            // 
            btnGorevliEkle.BackColor = Color.FromArgb(15, 95, 92);
            btnGorevliEkle.FlatAppearance.BorderSize = 0;
            btnGorevliEkle.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 122, 118);
            btnGorevliEkle.FlatStyle = FlatStyle.Flat;
            btnGorevliEkle.ForeColor = Color.White;
            btnGorevliEkle.Location = new Point(380, 142);
            btnGorevliEkle.Name = "btnGorevliEkle";
            btnGorevliEkle.Size = new Size(120, 30);
            btnGorevliEkle.TabIndex = 28;
            btnGorevliEkle.Text = "Personel Ekle";
            btnGorevliEkle.UseVisualStyleBackColor = false;
            btnGorevliEkle.Click += btnGorevliEkle_Click;
            // 
            // txtYeniSifre
            // 
            txtYeniSifre.Location = new Point(190, 145);
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.Size = new Size(170, 30);
            txtYeniSifre.TabIndex = 27;
            // 
            // txtYeniAd
            // 
            txtYeniAd.Location = new Point(0, 145);
            txtYeniAd.Name = "txtYeniAd";
            txtYeniAd.Size = new Size(170, 30);
            txtYeniAd.TabIndex = 26;
            // 
            // btnYerlestir
            // 
            btnYerlestir.BackColor = Color.FromArgb(15, 95, 92);
            btnYerlestir.FlatAppearance.BorderSize = 0;
            btnYerlestir.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 122, 118);
            btnYerlestir.FlatStyle = FlatStyle.Flat;
            btnYerlestir.ForeColor = Color.White;
            btnYerlestir.Location = new Point(190, 82);
            btnYerlestir.Name = "btnYerlestir";
            btnYerlestir.Size = new Size(140, 30);
            btnYerlestir.TabIndex = 25;
            btnYerlestir.Text = "Odaya Yerleştir";
            btnYerlestir.UseVisualStyleBackColor = false;
            btnYerlestir.Click += btnYerlestir_Click;
            // 
            // cmbOda
            // 
            cmbOda.BackColor = Color.White;
            cmbOda.FormattingEnabled = true;
            cmbOda.Location = new Point(0, 85);
            cmbOda.Name = "cmbOda";
            cmbOda.Size = new Size(170, 31);
            cmbOda.TabIndex = 24;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(166, 58, 58);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(410, 22);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(120, 30);
            btnSil.TabIndex = 23;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.FromArgb(15, 95, 92);
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 122, 118);
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(280, 22);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(120, 30);
            btnEkle.TabIndex = 22;
            btnEkle.Text = "Kayıt Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // numYas
            // 
            numYas.Location = new Point(190, 25);
            numYas.Name = "numYas";
            numYas.Size = new Size(70, 30);
            numYas.TabIndex = 21;
            // 
            // txtKod
            // 
            txtKod.BackColor = Color.White;
            txtKod.Location = new Point(0, 25);
            txtKod.Name = "txtKod";
            txtKod.Size = new Size(170, 30);
            txtKod.TabIndex = 20;
            // 
            // pnlPersonel
            // 
            pnlPersonel.BackColor = Color.White;
            pnlPersonel.Controls.Add(label8);
            pnlPersonel.Controls.Add(label7);
            pnlPersonel.Controls.Add(cmbIhtiyac);
            pnlPersonel.Controls.Add(btnTamamla);
            pnlPersonel.Controls.Add(btnIhtıyacEkle);
            pnlPersonel.Controls.Add(btnNotEkle);
            pnlPersonel.Controls.Add(txtNot);
            pnlPersonel.Location = new Point(22, 632);
            pnlPersonel.Name = "pnlPersonel";
            pnlPersonel.Size = new Size(968, 230);
            pnlPersonel.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(0, 5);
            label8.Name = "label8";
            label8.Size = new Size(123, 23);
            label8.TabIndex = 6;
            label8.Text = "Görüşme Notu";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(0, 65);
            label7.Name = "label7";
            label7.Size = new Size(100, 23);
            label7.TabIndex = 5;
            label7.Text = "İhityaç Türü";
            // 
            // cmbIhtiyac
            // 
            cmbIhtiyac.FormattingEnabled = true;
            cmbIhtiyac.Location = new Point(0, 85);
            cmbIhtiyac.Name = "cmbIhtiyac";
            cmbIhtiyac.Size = new Size(170, 31);
            cmbIhtiyac.TabIndex = 4;
            // 
            // btnTamamla
            // 
            btnTamamla.BackColor = Color.FromArgb(15, 95, 92);
            btnTamamla.FlatAppearance.BorderSize = 0;
            btnTamamla.FlatAppearance.MouseOverBackColor = Color.White;
            btnTamamla.FlatStyle = FlatStyle.Flat;
            btnTamamla.ForeColor = Color.White;
            btnTamamla.Location = new Point(320, 82);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(120, 30);
            btnTamamla.TabIndex = 3;
            btnTamamla.Text = "Tamamlandı";
            btnTamamla.UseVisualStyleBackColor = false;
            btnTamamla.Click += btnTamamla_Click;
            // 
            // btnIhtıyacEkle
            // 
            btnIhtıyacEkle.BackColor = Color.FromArgb(15, 95, 92);
            btnIhtıyacEkle.FlatAppearance.BorderSize = 0;
            btnIhtıyacEkle.FlatAppearance.MouseOverBackColor = Color.White;
            btnIhtıyacEkle.FlatStyle = FlatStyle.Flat;
            btnIhtıyacEkle.ForeColor = Color.White;
            btnIhtıyacEkle.Location = new Point(190, 82);
            btnIhtıyacEkle.Name = "btnIhtıyacEkle";
            btnIhtıyacEkle.Size = new Size(120, 30);
            btnIhtıyacEkle.TabIndex = 2;
            btnIhtıyacEkle.Text = "İhtiyaç Ekle";
            btnIhtıyacEkle.UseVisualStyleBackColor = false;
            btnIhtıyacEkle.Click += btnIhtıyacEkle_Click;
            // 
            // btnNotEkle
            // 
            btnNotEkle.BackColor = Color.FromArgb(15, 95, 92);
            btnNotEkle.FlatAppearance.BorderSize = 0;
            btnNotEkle.FlatAppearance.MouseOverBackColor = Color.White;
            btnNotEkle.FlatStyle = FlatStyle.Flat;
            btnNotEkle.ForeColor = Color.White;
            btnNotEkle.Location = new Point(520, 22);
            btnNotEkle.Name = "btnNotEkle";
            btnNotEkle.Size = new Size(120, 30);
            btnNotEkle.TabIndex = 1;
            btnNotEkle.Text = "Not Ekle";
            btnNotEkle.UseVisualStyleBackColor = false;
            btnNotEkle.Click += btnNotEkle_Click;
            // 
            // txtNot
            // 
            txtNot.BorderStyle = BorderStyle.FixedSingle;
            txtNot.Location = new Point(0, 25);
            txtNot.Name = "txtNot";
            txtNot.Size = new Size(500, 30);
            txtNot.TabIndex = 0;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 246);
            ClientSize = new Size(1015, 866);
            Controls.Add(pnlPersonel);
            Controls.Add(pnlYonetici);
            Controls.Add(lstKayitlar);
            Controls.Add(btnCikis);
            Controls.Add(txtAra);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            pnlYonetici.ResumeLayout(false);
            pnlYonetici.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numYas).EndInit();
            pnlPersonel.ResumeLayout(false);
            pnlPersonel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAra;
        private Button btnCikis;
        private ListView lstKayitlar;
        private Panel pnlYonetici;
        private Panel pnlPersonel;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnGorevliEkle;
        private TextBox txtYeniSifre;
        private TextBox txtYeniAd;
        private Button btnYerlestir;
        private ComboBox cmbOda;
        private Button btnSil;
        private Button btnEkle;
        private NumericUpDown numYas;
        private TextBox txtKod;
        private Button btnTamamla;
        private Button btnIhtıyacEkle;
        private Button btnNotEkle;
        private TextBox txtNot;
        private ComboBox cmbIhtiyac;
        private Label label8;
        private Label label7;
    }
}