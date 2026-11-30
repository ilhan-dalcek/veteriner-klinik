using System.Text.Json;

namespace VeterinerKlinik.Yardimcilar;

// Session yalnızca metin ve sayı saklar; liste gibi nesneler JSON metnine çevrilerek yazılır
public static class SessionUzantilari
{
    public static void NesneYaz<T>(this ISession session, string anahtar, T deger)
    {
        session.SetString(anahtar, JsonSerializer.Serialize(deger));
    }

    // Anahtar session'da yoksa varsayılan değer döner (liste için null)
    public static T? NesneOku<T>(this ISession session, string anahtar)
    {
        var json = session.GetString(anahtar);
        if (json == null)
        {
            return default;
        }
        return JsonSerializer.Deserialize<T>(json);
    }
}
