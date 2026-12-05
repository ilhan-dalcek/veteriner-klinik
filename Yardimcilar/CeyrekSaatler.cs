using VeterinerKlinik.Models;

namespace VeterinerKlinik.Yardimcilar;

// Formlardaki saat listesi; müsaitlik formu ve randevu formu aynı listeyi kullanır
public static class CeyrekSaatler
{
    // Kliniğin en erken açılışından en geç kapanışına 15'er dakika
    public static List<TimeOnly> Listele(ICollection<CalismaSaati> calismaSaatleri)
    {
        var secenekler = new List<TimeOnly>();
        if (calismaSaatleri.Count == 0)
        {
            return secenekler;
        }

        var ilkDakika = calismaSaatleri.Min(saat => GunIcindekiDakika(saat.AcilisSaati));
        var sonDakika = calismaSaatleri.Max(saat => GunIcindekiDakika(saat.KapanisSaati));

        // Açılış çeyreğe denk gelmiyorsa bir sonraki çeyreğe ilerlenir (08.50 ise 09.00)
        if (ilkDakika % 15 != 0)
        {
            ilkDakika = ilkDakika + (15 - ilkDakika % 15);
        }

        for (var dakika = ilkDakika; dakika <= sonDakika; dakika += 15)
        {
            secenekler.Add(new TimeOnly(dakika / 60, dakika % 60));
        }

        return secenekler;
    }

    private static int GunIcindekiDakika(TimeOnly saat) => saat.Hour * 60 + saat.Minute;
}
