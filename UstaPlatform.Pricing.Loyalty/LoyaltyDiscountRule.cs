using UstaPlatform.Domain;

namespace UstaPlatform.Pricing.Loyalty;

public sealed class LoyaltyDiscountRule : IPricingRule
{
    public string Name => "Sadakat İndirimi";
    public int Priority => 5; // Öncelik sırası

    public decimal Apply(WorkOrder order, decimal currentPrice)
    {
        // Örnek: Ustanın puanı 5 ise %5 indirim uygula
        if (order.Usta.Puan >= 5)
            return currentPrice * 0.95m;

        return currentPrice;
    }
}