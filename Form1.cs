using Proje.KadinSiginmaEviSinif;

namespace Proje.KadinSiginmaEvi
{
    public partial class Form1 : Form
    {
        private List<Kullanici> kullanicilar = new List<Kullanici>
        {
            new Yonetici("admin", "1234"),
            new Personel("personel", "1111")
        };
        private List<Kadin> kadinlar = new List<Kadin> { new Kadin("K001", 30) };

        private List<Oda> odalar = new List<Oda> { new Oda(101, 2), new Oda(102, 2) , new Oda(103, 3) , new Oda(104, 3) };
        public Form1()
        {
            InitializeComponent();
        }

        private void txtKullanici_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            Kullanici aktif = kullanicilar.Find(k => k.KullaniciAdi == txtKullanici.Text && k.SifreDogruMu(txtSifre.Text));

            if (aktif == null)
            {
                MessageBox.Show("Hatalı giriş.");
                return;
            }

            txtSifre.Clear();
            Hide();
            new Form2(aktif, kadinlar, odalar, kullanicilar).ShowDialog();
            Show();
        }
    }
}
