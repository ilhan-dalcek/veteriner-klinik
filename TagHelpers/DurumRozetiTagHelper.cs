using Microsoft.AspNetCore.Razor.TagHelpers;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.TagHelpers;

// <durum-rozeti durum="@randevu.Durum" /> etiketi, randevunun durumunu renkli bir rozet olarak yazar
public class DurumRozetiTagHelper : TagHelper
{
    public RandevuDurumu Durum { get; set; }

    public override void Process(TagHelperContext baglam, TagHelperOutput cikti)
    {
        string metin;
        string renk;
        switch (Durum)
        {
            case RandevuDurumu.Onaylandi:
                metin = "Onaylandı";
                renk = "vk-rozet-yesil";
                break;
            case RandevuDurumu.Tamamlandi:
                metin = "Tamamlandı";
                renk = "vk-rozet-mor";
                break;
            case RandevuDurumu.Reddedildi:
                metin = "Reddedildi";
                renk = "vk-rozet-kirmizi";
                break;
            case RandevuDurumu.IptalEdildi:
                metin = "İptal edildi";
                renk = "vk-rozet-gri";
                break;
            default:
                metin = "Bekliyor";
                renk = "vk-rozet-sari";
                break;
        }

        // View'da etiket kendini kapatsa da çıktı açılış ve kapanış etiketiyle yazılır; yoksa metin görünmez
        cikti.TagName = "span";
        cikti.TagMode = TagMode.StartTagAndEndTag;
        cikti.Attributes.SetAttribute("class", "vk-rozet " + renk);
        cikti.Content.SetContent(metin);
    }
}
