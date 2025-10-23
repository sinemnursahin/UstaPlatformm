
namespace UstaPlatform.Domain;

public abstract class Entity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset KayitZamani { get; init; } = DateTimeOffset.UtcNow;
}

public sealed class Usta : Entity
{
    public required string Ad { get; init; }
    public required string Uzmanlik { get; init; } 
    public int Puan { get; set; } // 1-5
    public int Yogunluk { get; set; } // Günlük iş sayısı
    public Schedule Schedule { get; } = new();
}

public sealed class Vatandas : Entity
{
    public required string Ad { get; init; }
}

public sealed class Talep : Entity
{
    public required string Baslik { get; init; }     // "Sızıntı tamiri"
    public required string Kategori { get; init; }   // "Tesisat"
    public required DateOnly Tarih { get; init; }
    public required (int X, int Y) AdresKoordinati { get; init; }
    public bool AcilMi { get; init; } = false;
}

public sealed class WorkOrder : Entity
{
    public required Talep Talep { get; init; }
    public required Usta Usta { get; init; }
    public required DateOnly Tarih { get; init; }
    public required decimal TemelUcret { get; init; }
    public decimal HesaplananUcret { get; set; }
    public Route Rota { get; } = new();
}

// Fiyat kuralları arayüzü (OCP + DIP)
public interface IPricingRule
{
    string Name { get; }
    int Priority { get; } // Düşükten yükseğe sıralama için
    decimal Apply(WorkOrder order, decimal currentPrice);
}