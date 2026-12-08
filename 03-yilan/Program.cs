// Yılan: klasik yılan oyunu, konsolda gerçek zamanlı.
// Bu örnekte öğrenilenler: oyun döngüsü (oku - güncelle - çiz - bekle), Queue<T>, HashSet<T>,
// record struct, Console.KeyAvailable ve Console.SetCursorPosition.
//
// Çalıştırma:   dotnet run --project 03-yilan
// Aynı yemler:  dotnet run --project 03-yilan -- --tohum 42

using System.Text;

namespace Yilan;

/// <summary>
/// Alandaki bir kare. "record struct" eşitliği (==, Equals, GetHashCode) kendisi yazar;
/// bu sayede Konum'u HashSet içinde doğrudan kullanabiliriz.
/// </summary>
public readonly record struct Konum(int X, int Y);

public static class Program
{
    private const int Genislik = 20;
    private const int Yukseklik = 12;
    private const int BaslangicBekleme = 160; // milisaniye; küçüldükçe oyun hızlanır
    private const int EnKisaBekleme = 60;

    private static Random rnd = new Random();

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        // KeyAvailable ve SetCursorPosition gerçek bir terminal ister.
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Console.WriteLine("Bu oyun gerçek bir terminal penceresinde çalışır. PowerShell ya da komut isteminden başlat.");
            return;
        }

        int? tohum = TohumOku(args);
        if (tohum.HasValue)
        {
            rnd = new Random(tohum.Value);
        }

        bool tekrar;
        do
        {
            int skor = Oyna();
            Console.WriteLine($"Skorun: {skor}");
            TuslariTemizle();
            tekrar = TekrarSor();
        } while (tekrar);

        Console.WriteLine("Görüşürüz!");
    }

    /// <summary>Bir oyun oynatır ve skoru döndürür.</summary>
    private static int Oyna()
    {
        // Yılanın gövdesi: kuyruk kuyruğun başında, kafa sonunda.
        var govde = new Queue<Konum>();
        var dolu = new HashSet<Konum>();
        for (int x = 3; x <= 5; x++)
        {
            var k = new Konum(x, Yukseklik / 2);
            govde.Enqueue(k);
            dolu.Add(k);
        }
        Konum kafa = new Konum(5, Yukseklik / 2);
        (int dx, int dy) yon = (1, 0);
        int skor = 0;
        Konum? yem = YemKoy(dolu);
        string sonuc = "";

        EkraniHazirla();
        try
        {
            // OYUN DÖNGÜSÜ: her turda 1) tuşları oku 2) yılanı ilerlet 3) çiz 4) bekle
            while (true)
            {
                // 1) Tuşlar: bekleyen tüm tuşları oku, son geçerli yönü al.
                bool cikis = false;
                (int dx, int dy) yeniYon = yon;
                while (Console.KeyAvailable)
                {
                    ConsoleKey tus = Console.ReadKey(true).Key;
                    (int dx, int dy)? istek = YonBul(tus);
                    if (tus == ConsoleKey.Q || tus == ConsoleKey.Escape)
                    {
                        cikis = true;
                    }
                    else if (istek.HasValue)
                    {
                        // Yılan bir hamlede kendi içine geri dönemez.
                        bool tersMi = istek.Value.dx == -yon.dx && istek.Value.dy == -yon.dy;
                        if (!tersMi)
                        {
                            yeniYon = istek.Value;
                        }
                    }
                }
                if (cikis)
                {
                    sonuc = "Oyundan çıktın.";
                    break;
                }
                yon = yeniYon;

                // 2) İlerle
                var sonraki = new Konum(kafa.X + yon.dx, kafa.Y + yon.dy);
                if (sonraki.X < 0 || sonraki.Y < 0 || sonraki.X >= Genislik || sonraki.Y >= Yukseklik)
                {
                    sonuc = "Duvara çarptın!";
                    break;
                }

                bool yedi = yem.HasValue && sonraki == yem.Value;
                if (!yedi)
                {
                    // Uzamıyorsak kuyruk bir kare öne kayar; kuyruğun boşalttığı kareye girmek serbest.
                    Konum kuyruk = govde.Dequeue();
                    dolu.Remove(kuyruk);
                }
                if (dolu.Contains(sonraki))
                {
                    sonuc = "Kendine çarptın!";
                    break;
                }
                govde.Enqueue(sonraki);
                dolu.Add(sonraki);
                kafa = sonraki;

                if (yedi)
                {
                    skor++;
                    yem = YemKoy(dolu);
                    if (!yem.HasValue)
                    {
                        Ciz(govde, kafa, yem, skor);
                        sonuc = "Bütün alanı doldurdun, kazandın!";
                        break;
                    }
                }

                // 3) Çiz  4) Bekle (skor arttıkça bekleme kısalır, oyun hızlanır)
                Ciz(govde, kafa, yem, skor);
                Thread.Sleep(Math.Max(EnKisaBekleme, BaslangicBekleme - skor * 6));
            }
        }
        finally
        {
            ImleciGoster(true);
        }

        // Sonuç yazısını alanın altına yaz.
        Konumla(0, Yukseklik + 4);
        Console.WriteLine(sonuc);
        return skor;
    }

    /// <summary>Boş bir kareye yem koyar. Boş kare kalmadıysa null döner.</summary>
    private static Konum? YemKoy(HashSet<Konum> dolu)
    {
        var bos = new List<Konum>();
        for (int y = 0; y < Yukseklik; y++)
        {
            for (int x = 0; x < Genislik; x++)
            {
                var k = new Konum(x, y);
                if (!dolu.Contains(k))
                {
                    bos.Add(k);
                }
            }
        }
        if (bos.Count == 0)
        {
            return null;
        }
        return bos[rnd.Next(bos.Count)];
    }

    private static (int dx, int dy)? YonBul(ConsoleKey tus)
    {
        switch (tus)
        {
            case ConsoleKey.W:
            case ConsoleKey.UpArrow:
                return (0, -1);
            case ConsoleKey.S:
            case ConsoleKey.DownArrow:
                return (0, 1);
            case ConsoleKey.A:
            case ConsoleKey.LeftArrow:
                return (-1, 0);
            case ConsoleKey.D:
            case ConsoleKey.RightArrow:
                return (1, 0);
            default:
                return null;
        }
    }

    /// <summary>
    /// Bütün kareyi bir metin olarak hazırlayıp tek seferde yazar.
    /// Console.Clear yerine imleci başa almak, ekranın titremesini önler.
    /// </summary>
    private static void Ciz(Queue<Konum> govde, Konum kafa, Konum? yem, int skor)
    {
        var alan = new char[Genislik, Yukseklik];
        for (int y = 0; y < Yukseklik; y++)
        {
            for (int x = 0; x < Genislik; x++)
            {
                alan[x, y] = ' ';
            }
        }
        foreach (Konum k in govde)
        {
            alan[k.X, k.Y] = 'o';
        }
        alan[kafa.X, kafa.Y] = '@';
        if (yem.HasValue)
        {
            alan[yem.Value.X, yem.Value.Y] = '*';
        }

        var sb = new StringBuilder();
        sb.Append("=== YILAN ===   Skor: ").Append(skor).Append("   (Q: çıkış)    ").AppendLine();
        sb.Append('+').Append('-', Genislik).Append('+').AppendLine();
        for (int y = 0; y < Yukseklik; y++)
        {
            sb.Append('|');
            for (int x = 0; x < Genislik; x++)
            {
                sb.Append(alan[x, y]);
            }
            sb.Append('|').AppendLine();
        }
        sb.Append('+').Append('-', Genislik).Append('+').AppendLine();

        Konumla(0, 0);
        Console.Write(sb.ToString());
    }

    private static void EkraniHazirla()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Ekran temizlenemezse sorun değil, çizim yine üstten başlar.
        }
        ImleciGoster(false);
    }

    private static void ImleciGoster(bool goster)
    {
        try
        {
            Console.CursorVisible = goster;
        }
        catch (Exception)
        {
            // Bazı terminaller imleci gizlemeyi desteklemez; oyun yine çalışır.
        }
    }

    private static void Konumla(int x, int y)
    {
        try
        {
            Console.SetCursorPosition(x, y);
        }
        catch (Exception)
        {
            // Pencere çok küçükse konum ayarlanamayabilir.
        }
    }

    private static void TuslariTemizle()
    {
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }
    }

    private static bool TekrarSor()
    {
        Console.Write("Tekrar oynamak ister misin? (e/h): ");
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
