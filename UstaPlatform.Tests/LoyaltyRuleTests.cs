using UstaPlatform.Domain;
using UstaPlatform.Pricing.Loyalty;
using Xunit;

public class LoyaltyRuleTests
{
    [Fact]
    public void Loyalty_discount_applies_when_usta_puan_is_5_or_more()
    {
        var talep = new Talep
        {
            Baslik = "Kombi bakımı",
            Kategori = "Tesisat",
            Tarih = DateOnly.FromDateTime(DateTime.Today),
            AdresKoordinati = (0, 0)
        };

        var usta = new Usta { Ad = "Sadık Usta", Uzmanlik = "Tesisat", Puan = 5, Yogunluk = 0 };

        var order = new WorkOrder
        {
            Talep = talep,
            Usta = usta,
            Tarih = talep.Tarih,
            TemelUcret = 1000m
        };

        var rule = new LoyaltyDiscountRule();

        var result = rule.Apply(order, order.TemelUcret);

        Assert.Equal(950m, result);
    }
}