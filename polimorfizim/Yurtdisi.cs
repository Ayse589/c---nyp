using System;
using System.Collections.Generic;
using System.Text;

namespace polimorfizm
{
    internal class Yurtdisi:Kargo
         
    {
        public Yurtdisi(string takipNo,double agirlik) : base(takipNo, agirlik)
        {

        }
        public override double UcretHesapla()
        {
            return Agirlik * 19;
        }

    }
}
