using System.Diagnostics;
using IsBasvuruTakip.Data;
using IsBasvuruTakip.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsBasvuruTakip.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    // Pano: durumlara ve platformlara göre özet istatistikler
    public async Task<IActionResult> Index()
    {
        var durumlar = await db.Basvurular
            .GroupBy(b => b.Durum)
            .Select(g => new { Durum = g.Key, Sayi = g.Count() })
            .ToListAsync();

        var platformlar = await db.Basvurular
            .GroupBy(b => b.Platform ?? "Belirtilmemiş")
            .Select(g => new { Platform = g.Key, Sayi = g.Count() })
            .OrderByDescending(x => x.Sayi)
            .ToListAsync();

        var toplam = durumlar.Sum(d => d.Sayi);
        var olumlu = durumlar.Where(d => d.Durum is BasvuruDurumu.Mulakat or BasvuruDurumu.Teklif).Sum(d => d.Sayi);
        var yediGunOnce = DateTime.Today.AddDays(-7);

        var model = new PanoViewModel
        {
            Toplam = toplam,
            DurumSayilari = Enum.GetValues<BasvuruDurumu>()
                .ToDictionary(d => d, d => durumlar.FirstOrDefault(x => x.Durum == d)?.Sayi ?? 0),
            PlatformSayilari = platformlar.ToDictionary(p => p.Platform, p => p.Sayi),
            SonYediGun = await db.Basvurular.CountAsync(b => b.BasvuruTarihi >= yediGunOnce),
            OlumluOran = toplam == 0 ? 0 : Math.Round(100.0 * olumlu / toplam, 1),
            SonBasvurular = await db.Basvurular.AsNoTracking()
                .OrderByDescending(b => b.BasvuruTarihi).Take(5).ToListAsync()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
