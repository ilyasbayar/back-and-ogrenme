using Microsoft.EntityFrameworkCore;
using StokTakipMVC.Data;

var builder = WebApplication.CreateBuilder(args);


// Veritabanı Servisini Ekliyoruz
builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    /* 
1 builder.Services (Alet Çantası): Uygulamanın çalışırken kullanacağı aletlerin (servislerin) konulduğu çanta.
2 .AddDbContext<UygulamaDbContext> (Aleti Çantaya Koy): "Benim veritabanı yönetimimi yapacak sınıf UygulamaDbContexttir,
 bunu çantaya ekle ve hazır tut."
3 options.UseSqlServer(...) (Hangi Motor?): "Bu veritabanı MySQL değil, Oracle değil; SQL Server teknolojisiyle çalışacak."
4 builder.Configuration.GetConnectionString(...) (Adres Nerede?): "Adresi kafana göre bulma. Git appsettings.json dosyasını oku,
 orada DefaultConnection isminde bir adres var, işte o adrese bağlan."
*/

// MVC Servislerini Ekliyoruz
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Hata ayıklama ve yönlendirme ayarları
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();