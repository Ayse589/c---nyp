using System.Runtime.ConstrainedExecution;
using static System.Net.Mime.MediaTypeNames;

namespace sinavayonelik
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Murettebat> mlist = new List<Murettebat>();
            mlist.Add(new muhendis("ayse",10));
            mlist.Add(new robot("axy", 2,30));
            mlist.Add(new pilot("ali",7));
            int toplamenerji = 0;

            foreach (Murettebat m in mlist)
            {
                Console.WriteLine($"isim:{m.ad}\n enerjituketimi:{m.enerjiTuketimi()}\ngorev yili:{m.gorevYili}");
                toplamenerji += m.enerjiTuketimi();
                if (m is Itamiryapabilen tamirci)
                {
                    Console.WriteLine($"Onarım Raporu: {tamirci.tamirEt()}");
                }
                if (m is muhendis b)
                {  
                }
                else if (m is pilot p)
                {
                    p.ucus();
                }
                else if (m is robot r)
                {
                    Console.WriteLine($"batarya yuzdesi:{r.bataryaYuzdesi}");
                  
                }


            }
            Console.WriteLine("toplam enerji tuketim miktari:" + toplamenerji);
        }

    }
    }

//Program.cs(Test ve Polimorfizm)

//List<Murettebat> tipinde bir liste oluşturup içine en az bir Pilot, bir Muhendis ve bir Robot ekle.

//foreach döngüsüyle tüm liste elemanlarını gez:

//Her üyenin Ad ve EnerjiTuketimiHesapla() bilgisini ekrana yazdır.

//Eğer eleman ITamirYapabilen ise (is kontrolüyle), TamirEt() metodunu çağırıp sonucunu ekrana yazdır.

//Eğer eleman Pilot ise (is ile downcasting yaparak), sadece pilota özel olan UcusBaslat() metodunu çağır.

//Ayrıca döngünün dışında toplam enerji tüketimini hesaplayıp ekrana yazdır.

//Örnek Beklenen Çıktı (Değerlere Göre)
//Plaintext
//Selin - Günlük Enerji: 130
//Uçuş rotası hesaplandı, kalkışa hazır!
//Kaan - Günlük Enerji: 180
//Onarım Raporu: Oksijen filtresi ve güneş panelleri onarıldı.
//R-204 - Günlük Enerji: 50
//Onarım Raporu: Dış gövde kaynak işlemi tamamlandı.
//Toplam Enerji Tüketimi: 360