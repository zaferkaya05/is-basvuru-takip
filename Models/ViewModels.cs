namespace IsBasvuruTakip.Models;

public class BasvuruListeViewModel
{
    public IReadOnlyList<Basvuru> Basvurular { get; init; } = [];
    public string? Arama { get; init; }
    public BasvuruDurumu? Durum { get; init; }
    public string Siralama { get; init; } = "tarih_desc";
    public int Sayfa { get; init; } = 1;
    public int ToplamSayfa { get; init; } = 1;
    public int ToplamKayit { get; init; }
}

public class PanoViewModel
{
    public int Toplam { get; init; }
    public Dictionary<BasvuruDurumu, int> DurumSayilari { get; init; } = [];
    public Dictionary<string, int> PlatformSayilari { get; init; } = [];
    public int SonYediGun { get; init; }
    public double OlumluOran { get; init; }
    public IReadOnlyList<Basvuru> SonBasvurular { get; init; } = [];
}
