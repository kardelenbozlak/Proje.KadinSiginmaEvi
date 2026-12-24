using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.KadinSiginmaEviSinif
{
    public class Personel : Kullanici
    {
        public Personel(string ad, string sifre) : base(ad, sifre) { }
        public override string Rol { get { return "Personel"; } }
        public override bool KayitYonetebilir { get { return false; } }
        public override string Baslik { get { return "Görüşmeler"; } }
    }
}
