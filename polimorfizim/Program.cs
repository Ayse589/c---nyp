using System;
using System.Collections.Generic;

namespace polimorfizm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Kargo> gonderiler = new List<Kargo>();

            gonderiler.Add(new standartkargo("TR101", 5));
            gonderiler.Add(new hizlikargo("TR202", 3));
            gonderiler.Add(new Yurtdisi("TR122",4));

            foreach (Kargo k in gonderiler)
            {
                Console.WriteLine($"Takip No: {k.TakipNo} - Ücret: {k.UcretHesapla()} TL");
            }
        }
    }
}