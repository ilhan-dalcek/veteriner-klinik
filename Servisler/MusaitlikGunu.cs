using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Müsaitlik tablosunun bir günü: kliniğin o günkü saati (kapalıysa null) ve hekimin o günkü aralıkları
public record MusaitlikGunu(DayOfWeek Gun, CalismaSaati? KlinikSaati, List<MusaitlikSaati> Araliklar);
