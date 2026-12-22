using System;
using System.Collections.Generic;
using System.Text;

namespace kalitim1
{
    internal class Yazilimci : Calisan
    {
        public string ProgramlamaDili { get; set; }
            
        public Yazilimci(string adSoyad, double maas, string programlamaDili) : base(adSoyad, maas)
        {
            ProgramlamaDili = programlamaDili;
        }
        public void YazilimciBilgisi()
        {
            TemelBilgi(); // Ana sınıftaki metodu çağırdık
            Console.WriteLine($" | Dil: {ProgramlamaDili}");
        }
    }
}
