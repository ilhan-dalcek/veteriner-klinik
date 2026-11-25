using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Veritabanı bağlamı; bağlantı dizesi appsettings.json'daki VeriTabani'dan okunur
builder.Services.AddDbContext<VeriTabani>(secenekler =>
    secenekler.UseSqlServer(builder.Configuration.GetConnectionString("VeriTabani")));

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
app.UseRouting();

// Önce kim olduğu (giriş çerezi), sonra neye yetkisi olduğu kontrol edilir
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
