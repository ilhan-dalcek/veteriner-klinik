using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinik.Models;

// Kliniğin bir günkü açılış ve kapanış saati
// Bir kliniğin her günü için tek satır olur
[Index(nameof(KlinikId), nameof(Gun), IsUnique = true)]
public class CalismaSaati
{
    public int Id { get; set; }

    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }

    public DayOfWeek Gun { get; set; }
    public TimeOnly AcilisSaati { get; set; }
    public TimeOnly KapanisSaati { get; set; }

    // Aralık kliniğin o günkü saatlerine sığıyor mu, hekim aralıkları bununla denetlenir
    public bool Kapsar(TimeOnly baslangic, TimeOnly bitis)
    {
        return AcilisSaati <= baslangic && bitis <= KapanisSaati;
    }
}
