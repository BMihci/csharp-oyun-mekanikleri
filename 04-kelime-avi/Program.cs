// Kelime Avı: kahve ve kafe temalı Türkçe adam asmaca.
// Bu örnekte öğrenilenler: string ve char işlemleri, CultureInfo ile Türkçe büyük harf (i -> İ),
// List<T>, HashSet<char>, StringBuilder ve string.Join.
//
// Çalıştırma:      dotnet run --project 04-kelime-avi
// Aynı kelimeler:  dotnet run --project 04-kelime-avi -- --tohum 42

using System.Globalization;
using System.Text;

namespace KelimeAvi;

public static class Program
{
    private const int YanlisHakki = 7;

    // Kelimeler büyük harfle ve Türkçe karakterlerle yazıldı.
    private static readonly List<string> Kelimeler = new List<string>
    {
        "KAHVE", "LATTE", "ÇEKİRDEK", "FİNCAN", "KÖPÜK", "BARİSTA", "ŞEKER", "DEMLİK",
        "ESPRESSO", "TARÇIN", "KAVURMA", "ÖĞÜTÜCÜ", "BARDAK", "SÜTLÜ", "LOKUM",
        "KURABİYE", "MOKA", "PİPET", "TELVE", "CEZVE"
    };

    private static Random rnd = new Random();
    private static CultureInfo turkce = CultureInfo.InvariantCulture;

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            Console.InputEncoding = Encoding.UTF8; // Türkçe harfleri (ç, ğ, ı, ö, ş, ü) okuyabilmek için
        }
        catch (Exception)
        {
            // Bazı terminallerde girdi kodlaması değiştirilemez; oyun yine çalışır.
        }

        try
        {
            turkce = CultureInfo.GetCultureInfo("tr-TR");
        }
        catch (CultureNotFoundException)
        {
            // Türkçe kültür bulunamazsa genel kurallar kullanılır (i -> I olur).
        }

        int? tohum = TohumOku(args);
        if (tohum.HasValue)
        {
            rnd = new Random(tohum.Value);
        }

        Console.WriteLine("=== KELİME AVI ===");
        Console.WriteLine("Kahve ve kafe temalı gizli kelimeyi bul. Her seferinde bir harf yaz;");
        Console.WriteLine("kelimeyi bildiğini düşünüyorsan tamamını yazabilirsin.");

        int kazanilan = 0, oynanan = 0;
        bool tekrar;
        do
        {
            oynanan++;
            if (Oyna())
            {
                kazanilan++;
            }
            Console.WriteLine($"Skor: {kazanilan}/{oynanan}");
            tekrar = TekrarSor();
        } while (tekrar);

        Console.WriteLine("Görüşürüz!");
    }

    /// <summary>Bir tur oynatır. Kelime bulunduysa true döner.</summary>
    private static bool Oyna()
    {
        string kelime = Kelimeler[rnd.Next(Kelimeler.Count)];
        var tahminler = new HashSet<char>();   // denenen bütün harfler
        var yanlislar = new List<char>();      // yanlış harfler, deneme sırasıyla
        int kalanHak = YanlisHakki;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Kelime: " + Maskele(kelime, tahminler) + $"   ({kelime.Length} harf)");
            Console.WriteLine("Kalan hak: " + new string('●', kalanHak) + new string('○', YanlisHakki - kalanHak));
            if (yanlislar.Count > 0)
            {
                Console.WriteLine("Yanlış harfler: " + string.Join(" ", yanlislar));
            }

            if (Bulundu(kelime, tahminler))
            {
                Console.WriteLine($"*** Tebrikler! Kelime: {kelime} ***");
                return true;
            }
            if (kalanHak <= 0)
            {
                Console.WriteLine($"*** Hakkın bitti. Kelime: {kelime} ***");
                return false;
            }

            Console.Write("Harf ya da kelime: ");
            string? satir = Console.ReadLine();
            if (satir == null)
            {
                Console.WriteLine();
                Console.WriteLine($"Oyun bitti. Kelime: {kelime}");
                return false;
            }

            // Türkçe büyük harfe çevir: "i" -> "İ", "ı" -> "I"
            string giris = satir.Trim().ToUpper(turkce);
            if (giris.Length == 0)
            {
                continue;
            }
            if (!HepsiHarfMi(giris))
            {
                Console.WriteLine("Yalnızca harf yazabilirsin.");
                continue;
            }

            if (giris.Length == 1)
            {
                char harf = giris[0];
                if (tahminler.Contains(harf))
                {
                    Console.WriteLine($"'{harf}' harfini zaten denedin.");
                    continue;
                }
                tahminler.Add(harf);
                if (kelime.Contains(harf))
                {
                    int adet = HarfSay(kelime, harf);
                    Console.WriteLine(adet > 1 ? $"Evet! Kelimede {adet} tane '{harf}' var." : $"Evet! '{harf}' kelimede var.");
                }
                else
                {
                    yanlislar.Add(harf);
                    kalanHak--;
                    Console.WriteLine($"'{harf}' kelimede yok.");
                }
            }
            else
            {
                // Bütün kelimeyi tahmin etme
                if (giris == kelime)
                {
                    foreach (char c in kelime)
                    {
                        tahminler.Add(c);
                    }
                }
                else
                {
                    kalanHak--;
                    Console.WriteLine($"'{giris}' değil. Bir hakkın gitti.");
                }
            }
        }
    }

    /// <summary>Bilinmeyen harfleri alt çizgiyle gösterir: "K _ H _ E".</summary>
    private static string Maskele(string kelime, HashSet<char> tahminler)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < kelime.Length; i++)
        {
            if (i > 0)
            {
                sb.Append(' ');
            }
            char c = kelime[i];
            sb.Append(tahminler.Contains(c) ? c : '_');
        }
        return sb.ToString();
    }

    private static bool Bulundu(string kelime, HashSet<char> tahminler)
    {
        foreach (char c in kelime)
        {
            if (!tahminler.Contains(c))
            {
                return false;
            }
        }
        return true;
    }

    private static bool HepsiHarfMi(string metin)
    {
        foreach (char c in metin)
        {
            if (!char.IsLetter(c))
            {
                return false;
            }
        }
        return true;
    }

    private static int HarfSay(string kelime, char harf)
    {
        int adet = 0;
        foreach (char c in kelime)
        {
            if (c == harf)
            {
                adet++;
            }
        }
        return adet;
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
}
