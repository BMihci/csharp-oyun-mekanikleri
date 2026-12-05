// Hazine Avı: sisle kaplı 10x10 bir ızgarada gizli hazineyi bul, tuzaklardan kaçın.
// Bu örnekte öğrenilenler: iki boyutlu dizi, struct, Console.ReadKey ve ConsoleKey,
// Console.Clear, değer döndüren metotlar ve null olabilen tuple.
//
// Çalıştırma:   dotnet run --project 02-hazine-avi
// Aynı harita:  dotnet run --project 02-hazine-avi -- --tohum 42

using System.Text;

namespace HazineAvi;

/// <summary>Izgaradaki bir konum. struct: küçük, değer olarak kopyalanan veri.</summary>
public readonly struct Konum
{
    public int X { get; }
    public int Y { get; }

    public Konum(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Manhattan uzaklığı: yalnızca yatay ve dikey adımlarla kaç kare?</summary>
    public int Uzaklik(Konum diger) => Math.Abs(X - diger.X) + Math.Abs(Y - diger.Y);

    public bool AyniMi(Konum diger) => X == diger.X && Y == diger.Y;
}

public enum Kare
{
    Bos,
    Tuzak,
    Hazine
}

public static class Program
{
    private const int Boyut = 10;
    private const int TuzakSayisi = 12;
    private const int HamleSiniri = 40;
    private const int BaslangicCani = 3;

    private static Random rnd = new Random();

    // İki boyutlu diziler: [x, y] ile bir kareye ulaşılır.
    private static readonly Kare[,] harita = new Kare[Boyut, Boyut];
    private static readonly bool[,] acik = new bool[Boyut, Boyut];

    private static Konum oyuncu;
    private static Konum hazine;
    private static int can;
    private static int hamle;
    private static string mesaj = "";

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        int? tohum = TohumOku(args);
        if (tohum.HasValue)
        {
            rnd = new Random(tohum.Value);
        }

        bool tekrar;
        do
        {
            HaritaKur();
            Oyna();
            tekrar = TekrarSor();
        } while (tekrar);

        Console.WriteLine("Görüşürüz!");
    }

    private static void HaritaKur()
    {
        Array.Clear(harita);
        Array.Clear(acik);
        oyuncu = new Konum(0, 0);

        // Hazine, başlangıç noktasından en az 8 adım uzakta olsun.
        do
        {
            hazine = new Konum(rnd.Next(Boyut), rnd.Next(Boyut));
        } while (hazine.Uzaklik(oyuncu) < 8);
        harita[hazine.X, hazine.Y] = Kare.Hazine;

        // Tuzaklar: boş karelere ve başlangıca çok yakın olmayan yerlere.
        int yerlesen = 0;
        while (yerlesen < TuzakSayisi)
        {
            var k = new Konum(rnd.Next(Boyut), rnd.Next(Boyut));
            if (harita[k.X, k.Y] != Kare.Bos || k.Uzaklik(oyuncu) < 2)
            {
                continue;
            }
            harita[k.X, k.Y] = Kare.Tuzak;
            yerlesen++;
        }

        acik[oyuncu.X, oyuncu.Y] = true;
        can = BaslangicCani;
        hamle = 0;
        mesaj = "Hazineyi bul! W/A/S/D ya da ok tuşlarıyla yürü. Çıkmak için Q.";
    }

    private static void Oyna()
    {
        while (true)
        {
            Ciz();

            if (oyuncu.AyniMi(hazine))
            {
                Console.WriteLine($"*** Tebrikler! Hazineyi {hamle} hamlede buldun. ***");
                return;
            }
            if (can <= 0)
            {
                HepsiniAc();
                Ciz();
                Console.WriteLine("*** Canın bitti. Hazine H ile gösterilen yerdeydi. ***");
                return;
            }
            if (hamle >= HamleSiniri)
            {
                HepsiniAc();
                Ciz();
                Console.WriteLine($"*** {HamleSiniri} hamle doldu. Hazine H ile gösterilen yerdeydi. ***");
                return;
            }

            (int dx, int dy)? yon = YonOku();
            if (yon == null)
            {
                Console.WriteLine("Oyundan çıktın.");
                return;
            }
            Hareket(yon.Value.dx, yon.Value.dy);
        }
    }

    private static void Hareket(int dx, int dy)
    {
        int nx = oyuncu.X + dx;
        int ny = oyuncu.Y + dy;
        if (nx < 0 || ny < 0 || nx >= Boyut || ny >= Boyut)
        {
            mesaj = "Oraya gidemezsin, haritanın kenarı.";
            return;
        }

        oyuncu = new Konum(nx, ny);
        hamle++;
        bool ilkKez = !acik[nx, ny];
        acik[nx, ny] = true;

        if (harita[nx, ny] == Kare.Tuzak && ilkKez)
        {
            can--;
            mesaj = "Tuzak! Bir can kaybettin. " + Ipucu();
        }
        else
        {
            mesaj = Ipucu();
        }
    }

    /// <summary>Hazineye uzaklığa göre sıcak-soğuk ipucu.</summary>
    private static string Ipucu()
    {
        int u = oyuncu.Uzaklik(hazine);
        if (u == 0)
        {
            return "";
        }
        if (u <= 2)
        {
            return "Çok sıcak! Hazine çok yakında.";
        }
        if (u <= 4)
        {
            return "Sıcak.";
        }
        if (u <= 7)
        {
            return "Ilık.";
        }
        return "Soğuk.";
    }

    /// <summary>W/A/S/D ya da ok tuşlarını okur. Çıkış için null döner.</summary>
    private static (int dx, int dy)? YonOku()
    {
        while (true)
        {
            // Girdi bir dosyadan ya da başka bir programdan geliyorsa ReadKey çalışmaz; satır oku.
            if (Console.IsInputRedirected)
            {
                string? satir = Console.ReadLine();
                if (satir == null)
                {
                    return null;
                }
                satir = satir.Trim().ToLowerInvariant();
                if (satir.Length == 0)
                {
                    continue;
                }
                switch (satir[0])
                {
                    case 'w': return (0, -1);
                    case 's': return (0, 1);
                    case 'a': return (-1, 0);
                    case 'd': return (1, 0);
                    case 'q': return null;
                }
                continue;
            }

            ConsoleKey tus = Console.ReadKey(true).Key;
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
                case ConsoleKey.Q:
                case ConsoleKey.Escape:
                    return null;
            }
        }
    }

    private static void Ciz()
    {
        if (!Console.IsOutputRedirected)
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                // Bazı terminaller ekran temizlemeyi desteklemez; sorun değil.
            }
        }

        Console.WriteLine("=== HAZİNE AVI ===");
        Console.WriteLine("Can: " + new string('♥', can) + new string('·', BaslangicCani - can) + "   Hamle: " + hamle + "/" + HamleSiniri);
        Console.WriteLine();
        for (int y = 0; y < Boyut; y++)
        {
            var satir = new StringBuilder("  ");
            for (int x = 0; x < Boyut; x++)
            {
                satir.Append(KareSimgesi(x, y)).Append(' ');
            }
            Console.WriteLine(satir.ToString());
        }
        Console.WriteLine();
        Console.WriteLine("@ sen   . boş   X tuzak   ? keşfedilmedi");
        if (mesaj.Length > 0)
        {
            Console.WriteLine(mesaj);
        }
    }

    private static char KareSimgesi(int x, int y)
    {
        if (oyuncu.X == x && oyuncu.Y == y)
        {
            return '@';
        }
        if (!acik[x, y])
        {
            return '?';
        }
        return harita[x, y] switch
        {
            Kare.Tuzak => 'X',
            Kare.Hazine => 'H',
            _ => '.'
        };
    }

    private static void HepsiniAc()
    {
        for (int x = 0; x < Boyut; x++)
        {
            for (int y = 0; y < Boyut; y++)
            {
                acik[x, y] = true;
            }
        }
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
