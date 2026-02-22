// See https://aka.ms/new-console-template for more information



using System.Security.Cryptography.X509Certificates;


    class program
{
    static void Main(string[] args)
    {
        Araba araba1 = new("BMW", "M3", 2022, 20);

        araba1.BilgileriYazdir();

        araba1.Hizlan(50);
        araba1.BilgileriYazdir();

        araba1.Hizlan(180);
        araba1.BilgileriYazdir();

        araba1.Dur();
        araba1.BilgileriYazdir();
    }

}

class Araba
{

    public string? marka;
    public string? model;
    public int yil;
    public int hiz;

    public Araba(string? marka, string? model, int yil, int hiz)
    {
        this.marka = marka;
        this.model = model;
        this.yil = yil;
        this.hiz = hiz;
    }

    public Araba(string v1, string v2, int v3)
    {
    }

    public void BilgileriYazdir()
    {
        Console.WriteLine("Marka: " + marka);
        Console.WriteLine("Model: " + model);
        Console.WriteLine("Yıl: " + yil);
        Console.WriteLine("Hız: " + hiz);
    }

    public void Hizlan(int miktar)
    {
        hiz = hiz + miktar;
        Console.WriteLine("Yeni Hızınız: " + hiz);
    }

    public void Dur()
    {
        hiz = 0;
        Console.WriteLine("Araba durduruldu");
    }
}


