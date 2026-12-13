using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.ViewModels;

// Müsaitlik sayfasının modeli: hekimin haftası ve ekleme formu
// Hekim paneli ve yönetim aynı görünümü kullanır
public class MusaitlikSayfasiVM
{
    // Tablo kurucuda verilir, model tablosuz oluşturulamaz
    public MusaitlikSayfasiVM(MusaitlikTablosu tablo)
    {
        Tablo = tablo;
    }

    public MusaitlikTablosu Tablo { get; set; }

    public MusaitlikFormVM Form { get; set; } = new MusaitlikFormVM();

    // Yönetimde formlar hekimin numarasıyla gider (MusaitlikEkle/5), panelde numara yok
    public int? RotaHekimId { get; set; }

    // Panelin ana sayfasındaki özet salt okunurdur: ekleme formu ve silme düğmeleri çizilmez
    public bool Duzenlenebilir { get; set; } = true;
}
