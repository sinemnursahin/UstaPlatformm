using UstaPlatform.Domain;

namespace UstaPlatform.Pricing;

public sealed class WeekendSurchargeRule : IPricingRule
{
    public string Name => "Hafta Sonu Ek Ücret";
    public int Priority => 10;

    public decimal Apply(WorkOrder order, decimal currentPrice)
    {
        var dayOfWeek = new DateTime(order.Tarih.Year, order.Tarih.Month, order.Tarih.Day).DayOfWeek;
        bool weekend = dayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        return weekend ? currentPrice * 1.15m : currentPrice;
    }
}

public sealed class EmergencyFeeRule : IPricingRule
{
    public string Name => "Acil Çağrı Ücreti";
    public int Priority => 20;

    public decimal Apply(WorkOrder order, decimal currentPrice)
    {
        return order.Talep.AcilMi ? currentPrice + 150m : currentPrice;
    }
}
