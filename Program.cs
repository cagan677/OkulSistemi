using Microsoft.EntityFrameworkCore;
using OkulSistemi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Veritabanı Bağlantısını Sisteme Tanıtma
builder.Services.AddDbContext<OkulContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OkulBaglantisi")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Başlangıç sayfası olarak doğrudan Kayit sayfasını belirliyoruz
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Kayit}/{id?}");

app.Run();