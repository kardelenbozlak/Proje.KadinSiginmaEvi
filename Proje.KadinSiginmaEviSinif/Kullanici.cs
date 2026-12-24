using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.KadinSiginmaEviSinif
{
    public abstract class Kullanici : IBilgiVerebilir, IGirişYapabilir
    {
        private string sifre;
        public string KullaniciAdi { get; private set; }

        protected Kullanici(string kullaniciAdi, string sifre)
        {
            KullaniciAdi = kullaniciAdi;
            this.sifre = sifre;
        }

        public bool SifreDogruMu(string girilen) { return sifre == girilen; }

        public abstract string Rol { get; }
        public abstract bool KayitYonetebilir { get; }
        public virtual string Baslik { get { return "Kayıtlar"; } }

        public virtual string BilgiVer()
        {
            return KullaniciAdi + " (" + Rol + ")";
        }
    }
}
