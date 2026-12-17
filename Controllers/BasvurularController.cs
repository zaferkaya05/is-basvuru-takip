using IsBasvuruTakip.Data;
using IsBasvuruTakip.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsBasvuruTakip.Controllers;

public class BasvurularController(AppDbContext db) : Controller
{
    private const int SayfaBoyutu = 10;

    // GET: /Basvurular?arama=net&durum=Mulakat&siralama=sirket&sayfa=1
    public async Task<IActionResult> Index(string? arama, BasvuruDurumu? durum, string siralama = "tarih_desc", int sayfa = 1)
    {
        IQueryable<Basvuru> sorgu = db.Basvurular.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var a = arama.Trim();
            sorgu = sorgu.Where(b => b.Sirket.Contains(a) || b.Pozisyon.Contains(a) || (b.Sehir != null && b.Sehir.Contains(a)));
        }

        if (durum.HasValue)
            sorgu = sorgu.Where(b => b.Durum == durum.Value);

        sorgu = siralama switch
        {
            "tarih_asc" => sorgu.OrderBy(b => b.BasvuruTarihi),
            "sirket" => sorgu.OrderBy(b => b.Sirket),
            "pozisyon" => sorgu.OrderBy(b => b.Pozisyon),
            _ => sorgu.OrderByDescending(b => b.BasvuruTarihi)
        };

        var toplam = await sorgu.CountAsync();
        var toplamSayfa = Math.Max(1, (int)Math.Ceiling(toplam / (double)SayfaBoyutu));
        sayfa = Math.Clamp(sayfa, 1, toplamSayfa);

        var liste = await sorgu.Skip((sayfa - 1) * SayfaBoyutu).Take(SayfaBoyutu).ToListAsync();

        return View(new BasvuruListeViewModel
        {
            Basvurular = liste,
            Arama = arama,
            Durum = durum,
            Siralama = siralama,
            Sayfa = sayfa,
            ToplamSayfa = toplamSayfa,
            ToplamKayit = toplam
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var basvuru = await db.Basvurular.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        return basvuru is null ? NotFound() : View(basvuru);
    }

    public IActionResult Create() => View(new Basvuru());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Sirket,Pozisyon,Platform,Sehir,BasvuruTarihi,Durum,IlanUrl,Notlar")] Basvuru basvuru)
    {
        if (!ModelState.IsValid) return View(basvuru);

        db.Add(basvuru);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{basvuru.Sirket} başvurusu eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var basvuru = await db.Basvurular.FindAsync(id);
        return basvuru is null ? NotFound() : View(basvuru);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Sirket,Pozisyon,Platform,Sehir,BasvuruTarihi,Durum,IlanUrl,Notlar")] Basvuru basvuru)
    {
        if (id != basvuru.Id) return BadRequest();
        if (!ModelState.IsValid) return View(basvuru);

        if (!await db.Basvurular.AnyAsync(b => b.Id == id)) return NotFound();

        db.Update(basvuru);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{basvuru.Sirket} başvurusu güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // Hızlı durum güncelleme (liste ekranındaki açılır menüden)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumGuncelle(int id, BasvuruDurumu durum)
    {
        var basvuru = await db.Basvurular.FindAsync(id);
        if (basvuru is null) return NotFound();

        basvuru.Durum = durum;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var basvuru = await db.Basvurular.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        return basvuru is null ? NotFound() : View(basvuru);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var basvuru = await db.Basvurular.FindAsync(id);
        if (basvuru is not null)
        {
            db.Basvurular.Remove(basvuru);
            await db.SaveChangesAsync();
            TempData["Mesaj"] = $"{basvuru.Sirket} başvurusu silindi.";
        }
        return RedirectToAction(nameof(Index));
    }

    // CSV dışa aktarma (Excel ile açılabilir)
    public async Task<IActionResult> DisaAktar()
    {
        var liste = await db.Basvurular.AsNoTracking().OrderByDescending(b => b.BasvuruTarihi).ToListAsync();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Şirket;Pozisyon;Platform;Şehir;Tarih;Durum");
        foreach (var b in liste)
            sb.AppendLine(string.Join(';', Csv(b.Sirket), Csv(b.Pozisyon), Csv(b.Platform), Csv(b.Sehir), b.BasvuruTarihi.ToString("dd.MM.yyyy"), b.Durum));

        var bytes = System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"basvurular-{DateTime.Today:yyyyMMdd}.csv");

        static string Csv(string? s) => $"\"{(s ?? string.Empty).Replace("\"", "\"\"")}\"";
    }
}
