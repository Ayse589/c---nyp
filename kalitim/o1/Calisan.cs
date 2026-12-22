using System;
using System.Collections.Generic;
using System.Text;

namespace kalitim1
{
    internal class Calisan
    {
        public string adSoyad { get; set; }
        public double maas { get; set; }

        public Calisan(string AdSoyad, double Maas)
        {
        adSoyad = AdSoyad;

       maas = Maas  ;
        }

        public void TemelBilgi()
        {
        
            Console.WriteLine("Ad: " + adSoyad  );
        
            Console.WriteLine("Maaş: " + maas);
        }
    }
}
