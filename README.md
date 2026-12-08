# 🎲 C# Oyun Mekanikleri

C# öğrenirken her hafta küçük bir oyun mekaniği yazıyorum. Her klasör tek başına çalışan bir konsol oyunu; kod Türkçe açıklamalarla, öğrenmeyi kolaylaştıracak şekilde yazıldı.

## Mekanikler

| # | Oyun | Mekanik | Öğrenilenler |
|---|---|---|---|
| 01 | [Zar Savaşı](01-zar-savasi/Program.cs) | Sıra tabanlı dövüş, zar, basit yapay zekâ | Sınıf ve özellikler, enum, `Random`, döngüler, `switch`, metotlar |
| 02 | [Hazine Avı](02-hazine-avi/Program.cs) | Izgarada hareket, sis (keşfedilmemiş kareler), sıcak-soğuk ipucu | İki boyutlu dizi, `struct`, `Console.ReadKey` ve `ConsoleKey`, `Console.Clear`, null olabilen tuple |
| 03 | [Yılan](03-yilan/Program.cs) | Gerçek zamanlı oyun döngüsü, uzayan gövde, hızlanma | Oyun döngüsü, `Queue<T>`, `HashSet<T>`, `record struct`, `Console.KeyAvailable`, `SetCursorPosition` |

Yeni mekanikler haftalık olarak eklenir.

## Çalıştırma

Gereken: [.NET SDK](https://dotnet.microsoft.com/download) (LTS sürüm).

```bash
git clone https://github.com/BMihci/csharp-oyun-mekanikleri.git
cd csharp-oyun-mekanikleri
dotnet run --project 01-zar-savasi
```

Bilgisayarın kendine karşı oynamasını izlemek için:

```bash
dotnet run --project 01-zar-savasi -- --otomatik
```

`--tohum 42` eklenirse zarlar her seferinde aynı gelir; bir hatayı tekrar üretmek için kullanışlıdır.

## 01 · Zar Savaşı

İki savaşçı 30'ar canla başlar. Her tur üç hamleden birini seçersin:

- **Saldır:** İki zar at, toplamı kadar hasar ver. Çift zar gelirse +2.
- **Savun:** O tur gelen hasar yarıya iner, 1-3 can yenilersin.
- **Kritik:** Tek zar at. 5 ya da 6 gelirse zarın 3 katı hasar, yoksa ıska.

Bilgisayar canı azalınca savunmaya geçer, senin canın orta seviyedeyken kritik vuruş dener.

## 02 · Hazine Avı

```bash
dotnet run --project 02-hazine-avi
```

10x10'luk haritanın tamamı sisle kaplı (`?`). Sol üst köşeden başlarsın; **W/A/S/D** ya da **ok tuşlarıyla** yürürsün, **Q** çıkar.

- Haritada gizli bir hazine (`H`) ve 12 tuzak (`X`) var. Hazine başlangıca en az 8 adım uzakta.
- Her adımda hazineye ne kadar yakın olduğunu söyleyen bir ipucu alırsın: **soğuk, ılık, sıcak, çok sıcak**.
- Bir tuzağa ilk kez bastığında bir can kaybedersin. 3 canın ve 40 hamlen var.
- Kaybedersen harita açılır ve hazinenin yeri görünür.

## 03 · Yılan

```bash
dotnet run --project 03-yilan
```

Klasik yılan oyunu. **W/A/S/D** ya da **ok tuşlarıyla** yön verirsin, **Q** çıkar.

- Yem (`*`) yedikçe yılan bir kare uzar ve oyun biraz hızlanır.
- Duvara ya da kendi gövdene çarparsan oyun biter.
- Oyun, tuşa basmasan da akmaya devam eder: her turda bekleyen tuşlar okunur, yılan bir kare ilerler, ekran yeniden çizilir ve kısa bir süre beklenir. Bu döngü, gerçek zamanlı oyunların temelidir.
- Gerçek bir terminal penceresi ister (PowerShell, komut istemi ya da VS Code terminali).

---

© 2026 Barış Mıhçı
