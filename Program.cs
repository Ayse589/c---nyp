namespace kalitim1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Yazilimci y1 = new Yazilimci("Ayşe Ayata", 45000, "C#");
            y1.YazilimciBilgisi();
     
            Yonetici yonetici1 = new Yonetici("Mehmet Kaya", 65000, 12);
            yonetici1.YoneticiBilgisi();
        }
    }
}
