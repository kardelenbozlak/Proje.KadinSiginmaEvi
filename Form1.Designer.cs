namespace Proje.KadinSiginmaEvi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblKullanici = new Label();
            lblSifre = new Label();
            txtKullanici = new TextBox();
            txtSifre = new TextBox();
            btnGiris = new Button();
            SuspendLayout();
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Location = new Point(40, 22);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(92, 20);
            lblKullanici.TabIndex = 0;
            lblKullanici.Text = "Kullanıcı Adı";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(40, 77);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(39, 20);
            lblSifre.TabIndex = 1;
            lblSifre.Text = "Şifre";
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(40, 45);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(240, 27);
            txtKullanici.TabIndex = 2;
            txtKullanici.TextChanged += txtKullanici_TextChanged;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(40, 100);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(240, 27);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(15, 95, 92);
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(40, 145);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(240, 35);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // Form1
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 246);
            ClientSize = new Size(318, 192);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtKullanici);
            Controls.Add(lblSifre);
            Controls.Add(lblKullanici);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kadın Sığınma Evi Sistemi";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKullanici;
        private Label lblSifre;
        private TextBox txtKullanici;
        private TextBox txtSifre;
        private Button btnGiris;
    }
}
