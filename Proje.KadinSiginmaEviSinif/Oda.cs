using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.KadinSiginmaEviSinif
{
    public class Oda
    {
        private List<Kadin> kalanlar = new List<Kadin>();
        public int OdaNo { get; private set; }
        public int Kapasite { get; private set; }

        public Oda(int odaNo, int kapasite)
        {
            OdaNo = odaNo;
            Kapasite = kapasite;
        }

        public bool Yerlestir(Kadin kadin)
        {
            if (kadin.Oda == this) return true;
            if (kalanlar.Count >= Kapasite) return false;   
            if (kadin.Oda != null) kadin.Oda.Cikar(kadin);
            kalanlar.Add(kadin);
            kadin.Oda = this;
            return true;
        }

        public void Cikar(Kadin kadin)
        {
            kalanlar.Remove(kadin);
            kadin.Oda = null;
        }
        public override string ToString()
        {
            return "Oda " + OdaNo + " (" + kalanlar.Count + "/" + Kapasite + ")";
        }
    }
}
