using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.KadinSiginmaEviSinif
{
    public class Kadin : IBilgiVerebilir , INotEdebilir
    {
        private List<string> notlar = new List<string>();
        private List<Ihtiyac> ihtiyaclar = new List<Ihtiyac>();
        public string KodAdi { get; private set; }
        public int Yas { get; private set; }
        public Oda Oda { get; internal set; }
        public int NotSayisi { get { return notlar.Count; } }
        public int BekleyenSayisi { get { return ihtiyaclar.FindAll(i => !i.Tamamlandi).Count; } }

        public Kadin(string kodAdi, int yas)
        {
            KodAdi = kodAdi;
            Yas = yas;
        }

        public void NotEkle(string not) { notlar.Add(not); }

        public void IhtiyacEkle(string tur) { ihtiyaclar.Add(new Ihtiyac(tur)); }

        public bool IhtiyacTamamla(string tur)
        {
            Ihtiyac ihtiyac = ihtiyaclar.Find(i => i.Tur == tur && !i.Tamamlandi);
            if (ihtiyac == null) return false;
            ihtiyac.Tamamla();
            return true;
        }

        public string BilgiVer()
        {
            string metin = "Kod adı: " + KodAdi + "\nYaş: " + Yas + "\n\nİhtiyaçlar:";
            foreach (Ihtiyac i in ihtiyaclar)
                metin += "\n- " + i.Tur + (i.Tamamlandi ? " (tamamlandı)" : " (bekliyor)");
            return metin + "\n\nNotlar:\n" + string.Join("\n", notlar);
        }
    }
}
