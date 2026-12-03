using System.Globalization;

namespace VeterinerKlinik.Yardimcilar;

// Haftanın günlerini ekranda pazartesiden başlayarak ve Türkçe adlarıyla göstermek için
public static class HaftaGunleri
{
    // DayOfWeek pazardan başlar (Sunday = 0); hafta pazartesi başladığı için sıra elle verilir
    public static readonly DayOfWeek[] Sirali = new[]
    {
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
        DayOfWeek.Saturday,
        DayOfWeek.Sunday
    };

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    // Günün Türkçe adı: Monday için "Pazartesi"
    public static string Ad(DayOfWeek gun) => Turkce.DateTimeFormat.GetDayName(gun);

    // Günün kısa adı: Monday için "Pzt"
    public static string KisaAd(DayOfWeek gun) => Turkce.DateTimeFormat.GetAbbreviatedDayName(gun);

    // Cümle içinde kullanılan küçük harfli ad: Monday için "pazartesi"
    public static string KucukHarfliAd(DayOfWeek gun) => Ad(gun).ToLower(Turkce);
}
