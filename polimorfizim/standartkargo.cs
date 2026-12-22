using System;
using System.Collections.Generic;
using System.Text;

namespace polimorfizm
{
    internal class standartkargo : Kargo
    {
        public standartkargo(string takipNo, double agirlik) : base(takipNo, agirlik)
        {

        }
        public override double UcretHesapla()
        {
            return Agirlik * 12;
        }
    }
}
