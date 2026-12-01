# 🎲 C# Oyun Mekanikleri

C# öğrenirken her hafta küçük bir oyun mekaniği yazıyorum. Her klasör tek başına çalışan bir konsol oyunu; kod Türkçe açıklamalarla, öğrenmeyi kolaylaştıracak şekilde yazıldı.

## Mekanikler

| # | Oyun | Mekanik | Öğrenilenler |
|---|---|---|---|
| 01 | [Zar Savaşı](01-zar-savasi/Program.cs) | Sıra tabanlı dövüş, zar, basit yapay zekâ | Sınıf ve özellikler, enum, `Random`, döngüler, `switch`, metotlar |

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

---

© 2026 Barış Mıhçı
