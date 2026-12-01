// Zar Savaşı: sıra tabanlı, zarla oynanan küçük bir dövüş oyunu.
// Bu örnekte öğrenilenler: sınıf ve özellikler, enum, Random, while/do-while döngüleri,
// switch ifadesi, metotlar ve komut satırı argümanları.
//
// Çalıştırma:        dotnet run --project 01-zar-savasi
// Bot bota oynasın:  dotnet run --project 01-zar-savasi -- --otomatik
// Aynı zarlar:       dotnet run --project 01-zar-savasi -- --otomatik --tohum 42

using System.Text;

namespace ZarSavasi;

/// <summary>Oyuncu ya da bilgisayar: adı, canı ve o turda savunmada olup olmadığı.</summary>
public class Savasci
{
    public string Ad { get; }
    public int MaksimumCan { get; }
    public int Can { get; private set; }
    public bool Savunmada { get; set; }
    public bool HayattaMi => Can > 0;

    public Savasci(string ad, int maksimumCan)
    {
        Ad = ad;
        MaksimumCan = maksimumCan;
        Can = maksimumCan;
    }

    /// <summary>Hasar alır. Savunmadaysa hasar yarıya iner. Gerçekte alınan hasarı döndürür.</summary>
    public int HasarAl(int hasar)
    {
        if (Savunmada)
        {
            hasar /= 2;
        }
        int once = Can;
        Can = Math.Max(0, Can - hasar);
        return once - Can;
    }

    /// <summary>Can yeniler (en fazla maksimum cana kadar). Gerçekte yenilenen miktarı döndürür.</summary>
    public int Iyiles(int miktar)
    {
        int once = Can;
        Can = Math.Min(MaksimumCan, Can + miktar);
        return Can - once;
    }

    public string CanCubugu()
    {
        const int genislik = 20;
        int dolu = (int)Math.Round((double)Can / MaksimumCan * genislik);
        return "[" + new string('#', dolu) + new string('.', genislik - dolu) + "] " + Can + "/" + MaksimumCan;
    }
}

public enum Hamle
{
    Saldir,
    Savun,
    Kritik
}

public static class Program
{
    private const int BaslangicCani = 30;
    private static Random zar = new Random();
    private static bool otomatik;

    private static int ZarAt() => zar.Next(1, 7); // 1 ile 6 arası

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        otomatik = args.Contains("--otomatik");
        int? tohum = TohumOku(args);
        if (tohum.HasValue)
        {
            zar = new Random(tohum.Value);
        }

        Baslik();
        bool tekrar;
        do
        {
            OyunOyna();
            tekrar = !otomatik && TekrarSor();
        } while (tekrar);

        Console.WriteLine("Görüşürüz!");
    }

    private static void OyunOyna()
    {
        var oyuncu = new Savasci(otomatik ? "Bot" : "Sen", BaslangicCani);
        var bilgisayar = new Savasci("Bilgisayar", BaslangicCani);
        int tur = 1;

        while (oyuncu.HayattaMi && bilgisayar.HayattaMi && tur <= 100)
        {
            Console.WriteLine();
            Console.WriteLine($"========== {tur}. TUR ==========");
            Console.WriteLine($"{oyuncu.Ad,-12}{oyuncu.CanCubugu()}");
            Console.WriteLine($"{bilgisayar.Ad,-12}{bilgisayar.CanCubugu()}");

            Hamle oyuncuHamlesi = otomatik ? HamleSecBot(oyuncu, bilgisayar) : HamleSecOyuncu();
            Hamle bilgisayarHamlesi = HamleSecBot(bilgisayar, oyuncu);

            // Savunma, saldırılardan önce devreye girer.
            oyuncu.Savunmada = oyuncuHamlesi == Hamle.Savun;
            bilgisayar.Savunmada = bilgisayarHamlesi == Hamle.Savun;

            Uygula(oyuncu, bilgisayar, oyuncuHamlesi);
            if (bilgisayar.HayattaMi)
            {
                Uygula(bilgisayar, oyuncu, bilgisayarHamlesi);
            }
            tur++;
        }

        Console.WriteLine();
        if (!bilgisayar.HayattaMi)
        {
            Console.WriteLine($"*** {oyuncu.Ad} kazandı! ({tur - 1} tur) ***");
        }
        else if (!oyuncu.HayattaMi)
        {
            Console.WriteLine($"*** Bilgisayar kazandı. ({tur - 1} tur) ***");
        }
        else
        {
            Console.WriteLine("*** 100 tur doldu, berabere. ***");
        }
    }

    /// <summary>Hamleyi uygular ve ne olduğunu ekrana yazar.</summary>
    private static void Uygula(Savasci saldiran, Savasci hedef, Hamle hamle)
    {
        Bekle();
        switch (hamle)
        {
            case Hamle.Saldir:
            {
                int z1 = ZarAt(), z2 = ZarAt();
                int hasar = z1 + z2;
                string cift = "";
                if (z1 == z2)
                {
                    hasar += 2;
                    cift = " Çift zar! +2";
                }
                int alinan = hedef.HasarAl(hasar);
                string savunma = hedef.Savunmada ? " (savunma yarıya indirdi)" : "";
                Console.WriteLine($"{saldiran.Ad} saldırdı: [{z1}] [{z2}]{cift} -> {hedef.Ad} {alinan} hasar aldı{savunma}.");
                break;
            }
            case Hamle.Savun:
            {
                int iyilesen = saldiran.Iyiles((ZarAt() + 1) / 2);
                Console.WriteLine($"{saldiran.Ad} savunmaya geçti ve {iyilesen} can yeniledi.");
                break;
            }
            case Hamle.Kritik:
            {
                int z = ZarAt();
                if (z >= 5)
                {
                    int alinan = hedef.HasarAl(z * 3);
                    Console.WriteLine($"{saldiran.Ad} kritik vuruş denedi: [{z}] İSABET! -> {hedef.Ad} {alinan} hasar aldı.");
                }
                else
                {
                    Console.WriteLine($"{saldiran.Ad} kritik vuruş denedi: [{z}] ıskaladı.");
                }
                break;
            }
        }
    }

    private static Hamle HamleSecOyuncu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("  1) Saldır : iki zar at, toplam kadar hasar (çift zar +2)");
            Console.WriteLine("  2) Savun  : gelen hasar yarıya iner, 1-3 can yenilersin");
            Console.WriteLine("  3) Kritik : tek zar; 5 ya da 6 gelirse 3 katı hasar, yoksa ıska");
            Console.Write("Hamlen (1/2/3): ");

            string? giris = Console.ReadLine();
            if (giris == null)
            {
                return Hamle.Saldir; // girdi kapandıysa oyunu kilitlememek için
            }
            switch (giris.Trim().ToLowerInvariant())
            {
                case "1":
                case "s":
                    return Hamle.Saldir;
                case "2":
                case "v":
                    return Hamle.Savun;
                case "3":
                case "k":
                    return Hamle.Kritik;
                default:
                    Console.WriteLine("Lütfen 1, 2 ya da 3 yaz.");
                    break;
            }
        }
    }

    /// <summary>Basit yapay zekâ: canı azsa savunur, rakibi orta candaysa bazen kritik dener.</summary>
    private static Hamle HamleSecBot(Savasci ben, Savasci rakip)
    {
        double sans = zar.NextDouble();
        if (ben.Can <= 8 && sans < 0.6)
        {
            return Hamle.Savun;
        }
        if (rakip.Can >= 13 && rakip.Can <= 18 && sans < 0.35)
        {
            return Hamle.Kritik;
        }
        return Hamle.Saldir;
    }

    private static bool TekrarSor()
    {
        Console.Write("\nTekrar oynamak ister misin? (e/h): ");
        string? cevap = Console.ReadLine();
        return cevap != null && cevap.Trim().ToLowerInvariant().StartsWith("e");
    }

    private static int? TohumOku(string[] args)
    {
        int i = Array.IndexOf(args, "--tohum");
        if (i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int tohum))
        {
            return tohum;
        }
        return null;
    }

    private static void Bekle()
    {
        if (!otomatik)
        {
            Thread.Sleep(350);
        }
    }

    private static void Baslik()
    {
        Console.WriteLine("+----------------------------------+");
        Console.WriteLine("|        Z A R   S A V A Ş I       |");
        Console.WriteLine("+----------------------------------+");
        Console.WriteLine("İki savaşçı, 30'ar can. Son ayakta kalan kazanır.");
    }
}
