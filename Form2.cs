using Proje.KadinSiginmaEviSinif;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proje.KadinSiginmaEvi
{
    public partial class Form2 : Form
    {
        private List<Kadin> kadinlar;
        private List<Oda> odalar;
        private List<Kullanici> kullanicilar;
        public Form2(Kullanici aktif, List<Kadin> liste, List<Oda> odaListesi, List<Kullanici> kullaniciListesi)
        {
            InitializeComponent();

            pnlPersonel.Location = pnlYonetici.Location;
            ClientSize = new System.Drawing.Size(900, 550);

            kadinlar = liste;
            odalar = odaListesi;
            kullanicilar = kullaniciListesi;
            Text = aktif.Baslik + " - " + aktif.BilgiVer();

            
            pnlYonetici.Visible = aktif.KayitYonetebilir;
            pnlPersonel.Visible = !aktif.KayitYonetebilir;

            numYas.Minimum = 18;
            lstKayitlar.View = View.Details;
            lstKayitlar.FullRowSelect = true;
            lstKayitlar.MultiSelect = false;
            lstKayitlar.HideSelection = false;
            lstKayitlar.Columns.Add("Kod adı", 250);
            lstKayitlar.Columns.Add("Yaş", 100);
            lstKayitlar.Columns.Add("Not sayısı", 100);
            lstKayitlar.Columns.Add("Oda", 80);
            lstKayitlar.Columns.Add("Bekleyen ihtiyaç", 130);

            cmbOda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIhtiyac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIhtiyac.Items.AddRange(new object[] { "Hukuki", "Psikolojik", "Sağlık" });
            cmbIhtiyac.SelectedIndex = 0;
            txtYeniSifre.UseSystemPasswordChar = true;
            OdalariDoldur();
            Listele();
        }

        private void Listele()
        {
            lstKayitlar.Items.Clear();
            foreach (Kadin k in kadinlar)
            {
                if (k.KodAdi.IndexOf(txtAra.Text.Trim(), StringComparison.CurrentCultureIgnoreCase) < 0) continue;

                ListViewItem satir = new ListViewItem(new string[] { k.KodAdi, k.Yas.ToString(), k.NotSayisi.ToString(),k.Oda == null ? "-" : k.Oda.OdaNo.ToString(), k.BekleyenSayisi.ToString() });
                satir.Tag = k;
                lstKayitlar.Items.Add(satir);
            }
        }

        private Kadin SeciliKadin()
        {
            if (lstKayitlar.SelectedItems.Count == 0)
            {
                MessageBox.Show("Önce listeden bir kayıt seçin.");
                return null;
            }
            return (Kadin)lstKayitlar.SelectedItems[0].Tag;
        }
        

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void lstKayitlar_DoubleClick(object sender, EventArgs e)
        {
            Kadin k = SeciliKadin();
            if (k != null) MessageBox.Show(k.BilgiVer(), "Kayıt detayı");
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtKod.Text.Trim();
            if (ad == "" || kadinlar.Exists(k => k.KodAdi == ad))
            {
                MessageBox.Show("Kod adı boş veya zaten kayıtlı.");
                return;
            }
            kadinlar.Add(new Kadin(ad, (int)numYas.Value));
            txtKod.Clear();
            Listele();
        }

        private void OdalariDoldur()
        {
            cmbOda.Items.Clear();
            cmbOda.Items.AddRange(odalar.ToArray());
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            Kadin secili = SeciliKadin();
            if (secili == null) return;
            if (MessageBox.Show(secili.KodAdi + " silinsin mi?", "Onay",MessageBoxButtons.YesNo) != DialogResult.Yes) 
                return;
            if (secili.Oda != null) 
                secili.Oda.Cikar(secili);
            kadinlar.Remove(secili);
            OdalariDoldur();
            Listele();
        }

        private void btnYerlestir_Click(object sender, EventArgs e)
        {
            Kadin secili = SeciliKadin();
            Oda oda = cmbOda.SelectedItem as Oda;
            if (secili == null || oda == null) return;
            if (!oda.Yerlestir(secili)) MessageBox.Show("Bu oda dolu.");
            OdalariDoldur();
            Listele();
        }

        private void btnGorevliEkle_Click(object sender, EventArgs e)
        {
            string ad = txtYeniAd.Text.Trim();
            if (ad == "" || txtYeniSifre.Text == "" || kullanicilar.Exists(k => k.KullaniciAdi == ad))
            {
                MessageBox.Show("Ad ve şifre boş olamaz, ad kullanılmamış olmalı.");
                return;
            }
            kullanicilar.Add(new Personel(ad, txtYeniSifre.Text));
            txtYeniAd.Clear();
            txtYeniSifre.Clear();
            MessageBox.Show("Personel eklendi.");
        }

        private void btnNotEkle_Click(object sender, EventArgs e)
        {
            Kadin secili = SeciliKadin();
            if (secili == null || txtNot.Text.Trim() == "") return;
            secili.NotEkle(txtNot.Text.Trim());
            txtNot.Clear();
            Listele();

        }

        private void btnIhtıyacEkle_Click(object sender, EventArgs e)
        {
            Kadin secili = SeciliKadin();
            if (secili == null) return;
            secili.IhtiyacEkle(cmbIhtiyac.Text);
            Listele();
        }

        private void btnTamamla_Click(object sender, EventArgs e)
        {
            Kadin secili = SeciliKadin();
            if (secili == null) return;
            if (!secili.IhtiyacTamamla(cmbIhtiyac.Text))
                MessageBox.Show("Bu türde bekleyen ihtiyaç yok.");
            Listele();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
