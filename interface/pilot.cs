using System;
using System.Collections.Generic;
using System.Text;

namespace sinavayonelik
{
    internal class pilot:Murettebat
    {
        public override int enerjiTuketimi()
        {
            return 100 + (gorevYili * 10);


        }
        public pilot(string ad,int gorevYili) : base(ad, gorevYili)
        {
            
        }
        public void ucus()
        {
            Console.WriteLine("Uçuş rotası hesaplandı, kalkışa hazır!");
        }
    }
}
