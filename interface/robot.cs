using System;
using System.Collections.Generic;
using System.Text;

namespace sinavayonelik
{
    internal class robot:Murettebat,Itamiryapabilen
    {
        public int bataryaYuzdesi { get; set; }
        public override int enerjiTuketimi()
        {
            return 50;
        }
        public robot(string ad, int gorevYili,int bataryayuzdesi): base(ad, gorevYili)
        {
            this.bataryaYuzdesi = bataryayuzdesi;
        }
        public string tamirEt()
        {
            return "Dış gövde kaynak işlemi tamamlandı.";
        }
    }
}
