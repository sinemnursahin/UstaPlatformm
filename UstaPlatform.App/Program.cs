// UstaPlatform.App/Program.cs
using UstaPlatform.Domain;
using UstaPlatform.Pricing;
using UstaPlatform.Infrastructure;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("UstaPlatform çalışıyor...");

        // 1) Repository ve demo verileri
        var ustaRepo = new InMemoryUstaRepository();
        var woRepo = new InMemoryWorkOrderRepository();

        var ustalar = new[]
        {
            new Usta { Ad = "Selim Usta", Uzmanlik = "Tesisat", Puan = 4, Yogunluk = 1 },
            new Usta { Ad = "Murat Usta", Uzmanlik = "Elektrik", Puan = 5, Yogunluk = 0 },
            new Usta { Ad = "Sercan Usta", Uzmanlik = "Sızıntı", Puan = 4, Yogunluk = 2 }
        };
        foreach (var u in ustalar) ustaRepo.Add(u);

        var talep = new Talep
        {
            Baslik = "Sızıntı tamiri",
            Kategori = "Tesisat",
            Tarih = DateOnly.FromDateTime(DateTime.Today),
            AdresKoordinati = (12, 7),
            AcilMi = true
        };

        // 2) Dinamik eşleştirme: ilgili uzmanlık , skor tabanlı sıralama
        var adaylar = ustaRepo.GetAll().Where(u => u.Uzmanlik == talep.Kategori);
        var rnd = new Random();
        var secilen = adaylar
            .OrderByDescending(u =>
                (u.Puan * 10)
                - (u.Schedule.GetWorkload(talep.Tarih) * 5)
                + rnd.Next(-15, 15) // daha güçlü rastgelelik
            )
            .First();

        var workOrder = new WorkOrder
        {
            Talep = talep,
            Usta = secilen,
            Tarih = talep.Tarih,
            TemelUcret = 800m
        };

        // 3) PricingEngine: yerleşik kurallar + plug-in klasörü
        var engine = new PricingEngine(new IPricingRule[]
        {
            new WeekendSurchargeRule(),
            new EmergencyFeeRule()
        });

        var pluginFolder = Path.Combine(AppContext.BaseDirectory, "plugins");
        Directory.CreateDirectory(pluginFolder);
        engine.LoadPlugins(pluginFolder);

        workOrder.HesaplananUcret = engine.Calculate(workOrder);

        // 4) Rota: o günkü işler + yeni durak
        var mevcutDuraklar = secilen.Schedule[workOrder.Tarih].Select(w => w.Talep.AdresKoordinati);
        var rota = GeoHelper.BuildNaiveRoute(workOrder.Talep.AdresKoordinati, mevcutDuraklar);
        workOrder.Rota.Add(workOrder.Talep.AdresKoordinati.X, workOrder.Talep.AdresKoordinati.Y); // İlk durak: bu iş

        // 5) Schedule ve repo güncelleme
        secilen.Schedule.Add(workOrder);
        woRepo.Add(workOrder);

        // 6) Çıktı
        Console.WriteLine($"Seçilen usta: {secilen.Ad} ({secilen.Uzmanlik})");
        Console.WriteLine($"Temel ücret: {MoneyFormatter.TryFormatTRY(workOrder.TemelUcret)}");
        Console.WriteLine($"Kurallar: {string.Join(", ", engine.Rules.Select(r => r.Name))}");
        Console.WriteLine($"Hesaplanan ücret: {MoneyFormatter.TryFormatTRY(workOrder.HesaplananUcret)}");
        Console.WriteLine($"Günlük iş yükü: {secilen.Schedule.GetWorkload(workOrder.Tarih)}");
        Console.WriteLine($"Rota durak sayısı: {workOrder.Rota.Count}");
        Console.WriteLine("Demo tamamlandı.");

        // 7) Plug-in demo notu
        Console.WriteLine($"Plug-in klasörü: {pluginFolder}");
        Console.WriteLine("Yeni bir DLL (ör: LoyaltyDiscountRule.dll) bırakın ve programı yeniden çalıştırın.");
    }
}