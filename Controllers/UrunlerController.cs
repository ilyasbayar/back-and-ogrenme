using Microsoft.AspNetCore.Mvc;
using StokTakipMVC.Data;
using StokTakipMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace StokTakipMVC.Controllers
{
    public class UrunlerController : Controller
    {
        private readonly UygulamaDbContext _context;

        // Yapıcı Metot (Constructor): Veritabanı bağlantısını (Context) içeri alıyoruz.
        public UrunlerController(UygulamaDbContext context)
        {
            _context = context;
        }

        // GET: /Urunler/
        // Bu metot, sayfayı açtığında çalışır ve ürünleri listeler.
        public IActionResult Index()
        {
            // Veritabanındaki tüm ürünleri bir listeye çevirip sayfaya gönderiyoruz.
            var urunListesi = _context.Urunler.ToList(); 
            return View(urunListesi);
        }

        // GET: /Urunler/Ekle
        // Bu metot, sadece boş ekleme formunu gösterir.
        public IActionResult Ekle()
        {
            return View();
        }

        // POST: /Urunler/Ekle
        // Bu metot, form doldurulup "Kaydet"e basılınca çalışır.
        [HttpPost]
        public IActionResult Ekle(Urun yeniUrun)
        {
            if (ModelState.IsValid)
            {
                _context.Urunler.Add(yeniUrun); // Veritabanına ekle
                _context.SaveChanges();         // Değişiklikleri kaydet
                return RedirectToAction("Index"); // Listeye geri dön
            }
            return View(yeniUrun);
        }
    // --- DÜZENLEME (UPDATE) KISMI ---

        // 1. Düzenleme Sayfasını Getir (GET)---------------------------------------------
        // Kullanıcı "Düzenle" butonuna bastığında bu çalışır.
        public IActionResult Duzenle(int? id)
        {
            if (id == null)
            {
                return NotFound(); // ID gelmediyse hata ver
            }

            // Veritabanından o ID'ye sahip ürünü bulup getir
            var urun = _context.Urunler.Find(id);

            if (urun == null)
            {
                return NotFound(); // Ürün bulunamazsa hata ver
            }

            return View(urun); // Ürünü düzenleme sayfasına gönder (Formu dolu getirir)
        }

        // 2. Değişiklikleri Kaydet (POST)------------------------------------------------
        // Kullanıcı formu değiştirip "Güncelle" butonuna bastığında bu çalışır.
        [HttpPost]
        public IActionResult Duzenle(Urun guncelUrun)
        {
            if (ModelState.IsValid)
            {
                _context.Urunler.Update(guncelUrun); // Güncelle komutu
                _context.SaveChanges();              // Veritabanına yaz
                return RedirectToAction("Index");    // Listeye dön
            }
            return View(guncelUrun);
        }

        // --- SİLME (DELETE) KISMI -----------------------------------------------------

        // Kullanıcı "Sil" butonuna bastığında çalışır
        public IActionResult Sil(int id)
        {
            var urun = _context.Urunler.Find(id); // Silinecek ürünü bul
            if (urun != null)
            {
                _context.Urunler.Remove(urun); // Listeden sil
                _context.SaveChanges();        // Veritabanına yaz (SQL'den siler)
            }
            return RedirectToAction("Index");  // Listeye dön
        }
    
    
    
    
    
    }
}