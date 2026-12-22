using System;
using System.Collections.Generic;
using System.Text;

namespace polimorfizm
{
    internal class Kargo
    
    {

        public string TakipNo { get; set; }
        public double Agirlik { get; set; }

        public Kargo(string takipNo, double agirlik)
        {
            TakipNo = takipNo;
            Agirlik = agirlik;

        }
        public virtual double UcretHesapla()
        {
            return Agirlik*10;
        }
    }
}
