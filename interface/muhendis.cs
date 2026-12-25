using System;
using System.Collections.Generic;
using System.Text;

namespace sinavayonelik
{
    internal class muhendis:Murettebat,Itamiryapabilen
    {
        public override int enerjiTuketimi()
        {
            return 150 + (gorevYili * 15);
        }
        public muhendis(string ad,int gorevYili) : base(ad, gorevYili)
        {

        }
        public string tamirEt()
        {
            return "Oksijen filtresi ve güneş panelleri onarıldı.";
        }
    }
}
