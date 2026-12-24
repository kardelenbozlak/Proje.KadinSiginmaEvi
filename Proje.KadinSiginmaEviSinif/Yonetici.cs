using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.KadinSiginmaEviSinif
{
    public class Yonetici : Kullanici
    {
        public Yonetici(string ad, string sifre) : base(ad, sifre) { }
        public override string Rol { get { return "Yönetici"; } }
        public override bool KayitYonetebilir { get { return true; } }
        public override string BilgiVer() { return base.BilgiVer() + " - tam yetkili"; }
    }
}
