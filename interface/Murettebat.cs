using System;
using System.Collections.Generic;
using System.Text;

namespace sinavayonelik
{
    internal abstract class Murettebat
    {
        public string ad {  get; set; }
        public int gorevYili { get; set; }
        public Murettebat(string ad, int gorevYili)
        {
            this.ad = ad;
            this.gorevYili = gorevYili;
        }

        public abstract int enerjiTuketimi();
    }
}
