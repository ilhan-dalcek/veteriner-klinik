using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinik.Kimlik;

// Identity hata mesajlarının Türkçesi; yalnızca bizim akışta çıkabilecek mesajlar ezilir
public class TurkceIdentityHatalari : IdentityErrorDescriber
{
    public override IdentityError DefaultError()
    {
        return new IdentityError
        {
            Code = nameof(DefaultError),
            Description = "Beklenmeyen bir hata oluştu."
        };
    }

    // Kullanıcı adı olarak e-posta kullanıldığı için mesajlar e-postadan söz eder
    public override IdentityError DuplicateUserName(string kullaniciAdi)
    {
        return new IdentityError
        {
            Code = nameof(DuplicateUserName),
            Description = $"{kullaniciAdi} adresiyle kayıtlı bir hesap zaten var."
        };
    }

    public override IdentityError InvalidUserName(string? kullaniciAdi)
    {
        return new IdentityError
        {
            Code = nameof(InvalidUserName),
            Description = "E-posta adresi yalnızca İngilizce harf, rakam ve - . _ @ + karakterlerini içerebilir."
        };
    }

    public override IdentityError PasswordTooShort(int uzunluk)
    {
        return new IdentityError
        {
            Code = nameof(PasswordTooShort),
            Description = $"Şifre en az {uzunluk} karakter olmalı."
        };
    }

    // Şifre değiştirirken mevcut şifre yanlış girildiğinde
    public override IdentityError PasswordMismatch()
    {
        return new IdentityError
        {
            Code = nameof(PasswordMismatch),
            Description = "Mevcut şifre hatalı."
        };
    }
}
