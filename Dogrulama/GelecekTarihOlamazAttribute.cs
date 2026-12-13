using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VeterinerKlinik.Dogrulama;

// Girilen tarih bugünden sonra olamaz, kural sunucuda ve tarayıcıda çalışır
[AttributeUsage(AttributeTargets.Property)]
public class GelecekTarihOlamazAttribute : ValidationAttribute, IClientModelValidator
{
    // {0} yerine alanın Display adı yazılır: "Doğum tarihi bugünden sonra olamaz."
    public GelecekTarihOlamazAttribute() : base("{0} bugünden sonra olamaz.")
    {
    }

    // Sunucudaki kontrol
    public override bool IsValid(object? deger)
    {
        // Boş değeri [Required] yakalar, burada yalnızca girilen tarihe bakılır
        var tarih = deger as DateOnly?;
        if (tarih == null)
        {
            return true;
        }

        var bugun = DateOnly.FromDateTime(DateTime.Now);
        return tarih.Value <= bugun;
    }

    // Kutuya data-val-gelecektarih yazılır, dogrulama-tr.js bu kuralı çalıştırır
    public void AddValidation(ClientModelValidationContext baglam)
    {
        baglam.Attributes.TryAdd("data-val", "true");
        baglam.Attributes.TryAdd("data-val-gelecektarih", FormatErrorMessage(baglam.ModelMetadata.GetDisplayName()));
    }
}
