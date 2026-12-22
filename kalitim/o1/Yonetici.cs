using System;
using System.Collections.Generic;
using System.Text;

namespace kalitim1
{
    internal class Yonetici : Calisan
    {
        public int SorumluKisiSayisi { get; set; }
        public Yonetici(string adSoyad, double maas, int sorumluKisiSayisi) : base(adSoyad, maas)
        {
            SorumluKisiSayisi = sorumluKisiSayisi;
        }
        public void YoneticiBilgisi()
        {
            TemelBilgi(); // Ana sınıftaki metodu çağırdık
            Console.WriteLine($" | Sorumlu oldugu Kişi Sayısı: {SorumluKisiSayisi}");
        }

    }
}
