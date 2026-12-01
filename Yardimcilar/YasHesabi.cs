namespace VeterinerKlinik.Yardimcilar;

// Doğum tarihinden ekranda gösterilen yaş: "3 yaş", "7 aylık"
public static class YasHesabi
{
    public static string Metin(DateOnly dogumTarihi)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Now);

        // Geçen tam ay sayısı; bu ay doğum gününe gelinmediyse son ay sayılmaz
        var ay = (bugun.Year - dogumTarihi.Year) * 12 + bugun.Month - dogumTarihi.Month;
        if (bugun.Day < dogumTarihi.Day)
        {
            ay--;
        }

        if (ay < 1)
        {
            return "1 aylıktan küçük";
        }
        if (ay < 12)
        {
            return $"{ay} aylık";
        }
        return $"{ay / 12} yaş";
    }
}
