using System.ComponentModel.DataAnnotations;

namespace IsBasvuruTakip.Models;

public enum BasvuruDurumu
{
    [Display(Name = "Başvuruldu")] Basvuruldu,
    [Display(Name = "İnceleniyor")] Inceleniyor,
    [Display(Name = "Mülakat")] Mulakat,
    [Display(Name = "Teklif")] Teklif,
    [Display(Name = "Reddedildi")] Reddedildi
}

public class Basvuru
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Şirket adı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Şirket")]
    public string Sirket { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pozisyon zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Pozisyon")]
    public string Pozisyon { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Platform")]
    public string? Platform { get; set; }

    [StringLength(50)]
    [Display(Name = "Şehir")]
    public string? Sehir { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Başvuru Tarihi")]
    public DateTime BasvuruTarihi { get; set; } = DateTime.Today;

    [Display(Name = "Durum")]
    public BasvuruDurumu Durum { get; set; } = BasvuruDurumu.Basvuruldu;

    [Url(ErrorMessage = "Geçerli bir bağlantı girin.")]
    [Display(Name = "İlan Bağlantısı")]
    public string? IlanUrl { get; set; }

    [StringLength(1000)]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }
}
