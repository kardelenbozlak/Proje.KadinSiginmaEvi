using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.KadinSiginmaEviSinif
{
    public class Ihtiyac
    {
        public string Tur { get; private set; }
        public bool Tamamlandi { get; private set; }

        public Ihtiyac(string tur) { Tur = tur; }
        public void Tamamla() { Tamamlandi = true; }
    }
}
