using System.ComponentModel.DataAnnotations;
using System.Reflection;
using IsBasvuruTakip.Models;

namespace IsBasvuruTakip.Helpers;

public static class EnumExtensions
{
    public static string GorunenAd(this Enum deger) =>
        deger.GetType().GetMember(deger.ToString()).First()
             .GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();

    public static string RozetSinifi(this BasvuruDurumu durum) => durum switch
    {
        BasvuruDurumu.Basvuruldu => "text-bg-secondary",
        BasvuruDurumu.Inceleniyor => "text-bg-info",
        BasvuruDurumu.Mulakat => "text-bg-warning",
        BasvuruDurumu.Teklif => "text-bg-success",
        BasvuruDurumu.Reddedildi => "text-bg-danger",
        _ => "text-bg-light"
    };
}
