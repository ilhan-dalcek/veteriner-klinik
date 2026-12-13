namespace VeterinerKlinik.Kimlik;

// Uygulamadaki rollerin adları, [Authorize] içinde yazım hatasını önler
public static class Roller
{
    public const string Admin = "Admin";
    public const string Veteriner = "Veteriner";
    public const string Uye = "Uye";
}
