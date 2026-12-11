using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol;
using VeterinerKlinik.AraKatmanlar;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Mcp;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.Veri;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(secenekler =>
{
    // Sayı ya da saat alanına geçersiz değer yazıldığında çıkan hazır mesajlar Türkçeleştirilir
    var mesajlar = secenekler.ModelBindingMessageProvider;
    mesajlar.SetValueMustBeANumberAccessor(alan => $"{alan} bir sayı olmalı.");
    mesajlar.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"\"{deger}\" {alan} için geçerli bir değer değil.");
    // Listede olmayan bir seçenek gönderildiğinde (ör. tanımsız gün numarası) bu mesaj çıkar
    mesajlar.SetValueIsInvalidAccessor(deger => $"\"{deger}\" geçerli bir değer değil.");
    mesajlar.SetValueMustNotBeNullAccessor(deger => "Bu alan boş bırakılamaz.");
    // Adresten gelen bir değer çevrilemediğinde (ör. rapor API'sinde ?baslangic=abc)
    mesajlar.SetNonPropertyAttemptedValueIsInvalidAccessor(deger => $"\"{deger}\" geçerli bir değer değil.");
});

// Veritabanı bağlamı; bağlantı dizesi appsettings.json'daki VeriTabani'dan okunur
builder.Services.AddDbContext<VeriTabani>(secenekler =>
    secenekler.UseSqlServer(builder.Configuration.GetConnectionString("VeriTabani"),
        // Birden çok liste tek sorguyla gelir (EF'nin varsayılanı); açıkça yazıldığı için uyarı çıkmaz
        sqlSecenekleri => sqlSecenekleri.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery)));

// Identity: kullanıcılar ve roller VeriTabani'ndaki AspNet tablolarında tutulur
builder.Services.AddIdentity<Kullanici, IdentityRole>(secenekler =>
    {
        // Admin şifresi "sau" olduğu için kurallar gevşek; üyelerden kayıt formunda 6 karakter istenir
        secenekler.Password.RequiredLength = 3;
        secenekler.Password.RequireDigit = false;
        secenekler.Password.RequireLowercase = false;
        secenekler.Password.RequireUppercase = false;
        secenekler.Password.RequireNonAlphanumeric = false;

        // Art arda 5 hatalı denemede hesap 5 dakika kilitlenir
        secenekler.Lockout.MaxFailedAccessAttempts = 5;
        secenekler.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<VeriTabani>()
    .AddErrorDescriber<TurkceIdentityHatalari>()
    .AddClaimsPrincipalFactory<KullaniciTalepFabrikasi>();

// Giriş çerezi: giriş gerektiğinde ve yetki yetmediğinde gidilecek sayfalar
builder.Services.ConfigureApplicationCookie(secenekler =>
{
    secenekler.LoginPath = "/Hesap/Giris";
    secenekler.LogoutPath = "/Hesap/Cikis";
    secenekler.AccessDeniedPath = "/Hesap/ErisimEngellendi";
    // Dönüş adresi ?ReturnUrl= yerine ?donusAdresi= ile taşınır
    secenekler.ReturnUrlParameter = "donusAdresi";
});

// Servisler: iş kuralları burada; sayfalar, REST API ve MCP araçları aynı servisleri kullanır
builder.Services.AddScoped<IKlinikServisi, KlinikServisi>();
builder.Services.AddScoped<IHizmetServisi, HizmetServisi>();
builder.Services.AddScoped<IUzmanlikServisi, UzmanlikServisi>();
builder.Services.AddScoped<IVeterinerServisi, VeterinerServisi>();
builder.Services.AddScoped<IMusaitlikServisi, MusaitlikServisi>();
builder.Services.AddScoped<IPanelServisi, PanelServisi>();
builder.Services.AddScoped<IEvcilHayvanServisi, EvcilHayvanServisi>();
builder.Services.AddScoped<IFotografServisi, FotografServisi>();
builder.Services.AddScoped<IAsiServisi, AsiServisi>();
builder.Services.AddScoped<IRandevuServisi, RandevuServisi>();
builder.Services.AddScoped<IMuayeneServisi, MuayeneServisi>();
builder.Services.AddScoped<IRaporServisi, RaporServisi>();
builder.Services.AddScoped<IMcpAnahtarServisi, McpAnahtarServisi>();

// Session: favori hekimler sunucunun belleğinde durur; tarayıcıda yalnızca anahtarı taşıyan çerez olur
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(secenekler =>
{
    // 20 dakika istek gelmezse session'daki bilgiler silinir
    secenekler.IdleTimeout = TimeSpan.FromMinutes(20);
});

// MCP sunucusu: yapay zekâ asistanı uygulamanın işlevlerini /mcp adresinden araç olarak çağırır.
// Araç sonuçlarında Türkçe harfler kaçış dizisine çevrilmeden olduğu gibi yazılır.
var mcpJsonAyarlari = new JsonSerializerOptions(McpJsonUtilities.DefaultOptions)
{
    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
};
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<McpAraclari>(mcpJsonAyarlari);

var app = builder.Build();

// Açılışta bekleyen migration'lar uygulanır, ardından roller ve admin hesabı eklenir
using (var kapsam = app.Services.CreateScope())
{
    var veriTabani = kapsam.ServiceProvider.GetRequiredService<VeriTabani>();
    await veriTabani.Database.MigrateAsync();
    await BaslangicVerisi.YukleAsync(kapsam.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Tarih ve sayılar her bilgisayarda Türkçe biçimde gösterilir (26.11.2026, 1.250,50)
var trTR = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trTR),
    SupportedCultures = new[] { trTR },
    SupportedUICultures = new[] { trTR }
});

// Her istek yöntemi, adresi, sonucu ve süresiyle günlüğe yazılır
app.UseMiddleware<IstekGunlugu>();

// 404 gibi durum kodlarında Türkçe bir sayfa gösterilir
app.UseStatusCodePagesWithReExecute("/Home/Durum", "?kod={0}");

app.UseRouting();

// Önce kim olduğu (giriş çerezi), sonra neye yetkisi olduğu kontrol edilir
app.UseAuthentication();
app.UseAuthorization();

// Session'ı okuyan her şey (controller'lar, view'lar) bu satırdan sonra çalışır
app.UseSession();

// /mcp isteklerinde kimliği giriş çerezi değil kişisel anahtar belirler; bu yüzden UseAuthentication'dan sonra gelir
app.UseMiddleware<McpAnahtarDenetimi>();

app.MapStaticAssets();

// id yalnızca sayı olabilir; /EvcilHayvan/Detay/abc gibi bir adres hiçbir action'a eşleşmez ve 404 döner
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id:int?}")
    .WithStaticAssets();

// MCP sunucusunun adresi; buraya yalnızca McpAnahtarDenetimi'nden geçen istekler ulaşır
app.MapMcp("/mcp");
// Sunucu oturumsuz çalışır, GET ile bildirim akışı açmaz; MCP kuralı bu durumda 405 ister.
// Yazılmasaydı geliştirme ortamında statik dosyaların yedek adresi 404 döndürürdü.
app.MapGet("/mcp", () => Results.StatusCode(StatusCodes.Status405MethodNotAllowed));

app.Run();
