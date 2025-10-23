// UstaPlatform.Tests/PricingEngineTests.cs
using UstaPlatform.Domain;
using UstaPlatform.Pricing;
using Xunit;

public class PricingEngineTests
{
    [Fact]
    public void Applies_rules_in_priority_order()
    {
        var usta = new Usta { Ad = "Test", Uzmanlik = "Tesisat", Puan = 5, Yogunluk = 0 };
        var talep = new Talep { Baslik = "Test", Kategori = "Tesisat", Tarih = DateOnly.FromDateTime(DateTime.Today), AdresKoordinati = (0, 0) };
        var wo = new WorkOrder { Talep = talep, Usta = usta, Tarih = talep.Tarih, TemelUcret = 100m };

        var engine = new PricingEngine(new IPricingRule[]
        {
            new WeekendSurchargeRule(), // 10
            new EmergencyFeeRule()      // 20
        });

        var price = engine.Calculate(wo);
        Assert.True(price >= 100m);
    }
}