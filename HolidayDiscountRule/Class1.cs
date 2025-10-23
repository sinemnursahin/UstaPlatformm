using UstaPlatform.Domain;

public class HolidayDiscountRule : IPricingRule
{
    public string Name => "Bayram İndirimi";

    public int Priority => throw new NotImplementedException();

    public decimal Apply(WorkOrder order, decimal currentPrice)
    {
        throw new NotImplementedException();
    }

    public decimal ApplyRule(decimal basePrice, Usta usta)
    {
        return basePrice * 0.85m; // %15 indirim
    }
}
