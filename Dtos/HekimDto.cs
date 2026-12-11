namespace VeterinerKlinik.Dtos;

// Hizmeti veren hekim; randevu_olustur aracına verilen veterinerId buradaki Id'dir
public class HekimDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
}
