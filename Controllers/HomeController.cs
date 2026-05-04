using Microsoft.AspNetCore.Mvc;
using OkulSistemi.Models;

namespace OkulSistemi.Controllers;

public class HomeController : Controller
{
    private readonly OkulContext _db;
    public HomeController(OkulContext db) { _db = db; }

    // 1. KAYIT OLMA SAYFASI
    public IActionResult Kayit()
    {
        return View();
    }

    // 2. KAYIT OLMA İŞLEMİ
    [HttpPost]
    public IActionResult Kayit(Kullanici yeniKullanici)
    {
        if (ModelState.IsValid)
        {
            _db.Kullanicilar.Add(yeniKullanici);
            _db.SaveChanges();
            return RedirectToAction("Basarili");
        }
        return View(yeniKullanici);
    }

    public IActionResult Basarili() => Content("Kayıt başarıyla tamamlandı!");

    // --- EKSİK OLAN KISIM BURASIYDI, BURAYI EKLE ---
    // 3. YÖNETİCİ PANELİ (Listeleme Sayfası)
    public IActionResult YoneticiPaneli()
    {
        // Veritabanındaki tüm kullanıcıları listeye çeker
        var liste = _db.Kullanicilar.ToList();
        
        // Bu listeyi YoneticiPaneli.cshtml dosyasına gönderir
        return View(liste);
    }
}