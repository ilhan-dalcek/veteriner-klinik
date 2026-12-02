using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VeterinerKlinik.Dogrulama;

// Yüklenen fotoğraf yalnızca .jpg, .jpeg ya da .png olabilir ve en fazla 2 MB olur; kural hem sunucuda hem tarayıcıda çalışır
[AttributeUsage(AttributeTargets.Property)]
public class IzinliResimAttribute : ValidationAttribute, IClientModelValidator
{
    // dogrulama-tr.js'teki izinliresim kuralı da aynı sınırları kullanır
    public const long EnBuyukBoyut = 2 * 1024 * 1024;
    public static readonly string[] IzinliUzantilar = new[] { ".jpg", ".jpeg", ".png" };

    public IzinliResimAttribute() : base("{0} .jpg ya da .png olmalı, en fazla 2 MB olabilir.")
    {
    }

    // Sunucudaki kontrol
    public override bool IsValid(object? deger)
    {
        // Dosya seçilmediyse bakılacak bir şey yok; fotoğraf isteğe bağlı
        var dosya = deger as IFormFile;
        if (dosya == null)
        {
            return true;
        }

        // Uzantı küçük harfe çevrilerek karşılaştırılır; FOTO.JPG de kabul edilir
        var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
        if (!IzinliUzantilar.Contains(uzanti))
        {
            return false;
        }

        return dosya.Length > 0 && dosya.Length <= EnBuyukBoyut;
    }

    // Tarayıcı için dosya kutusuna data-val-izinliresim yazılır
    public void AddValidation(ClientModelValidationContext baglam)
    {
        baglam.Attributes.TryAdd("data-val", "true");
        baglam.Attributes.TryAdd("data-val-izinliresim", FormatErrorMessage(baglam.ModelMetadata.GetDisplayName()));
    }
}
