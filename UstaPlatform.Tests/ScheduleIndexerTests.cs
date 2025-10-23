// UstaPlatform.Tests/ScheduleIndexerTests.cs
using UstaPlatform.Domain;
using Xunit;

public class ScheduleIndexerTests
{
    [Fact]
    public void Indexer_returns_list_for_date_and_allows_addition()
    {
        var usta = new Usta { Ad = "Murat", Uzmanlik = "Tesisat", Puan = 5, Yogunluk = 0 };
        var date = DateOnly.FromDateTime(DateTime.Today);

        var talep = new Talep { Baslik = "Sızıntı", Kategori = "Tesisat", Tarih = date, AdresKoordinati = (1, 2) };
        var wo = new WorkOrder { Talep = talep, Usta = usta, Tarih = date, TemelUcret = 500m };

        usta.Schedule.Add(wo);
        var list = usta.Schedule[date];

        Assert.Single(list);
        Assert.Equal(wo, list[0]);
    }
}