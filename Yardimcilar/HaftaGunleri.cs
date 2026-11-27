using System.Globalization;

namespace VeterinerKlinik.Yardimcilar;

// Haftanın günlerini ekranda pazartesiden başlayarak ve Türkçe adlarıyla göstermek için
public static class HaftaGunleri
{
    // DayOfWeek pazardan başlar (Sunday = 0); hafta pazartesi başladığı için sıra elle verilir
    public static readonly DayOfWeek[] Sirali =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
        DayOfWeek.Saturday,
        DayOfWeek.Sunday
    ];

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    // Günün Türkçe adı: Monday için "Pazartesi"
    public static string Ad(DayOfWeek gun) => Turkce.DateTimeFormat.GetDayName(gun);
}
