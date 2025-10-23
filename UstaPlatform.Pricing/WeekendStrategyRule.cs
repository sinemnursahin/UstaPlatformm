using UstaPlatform.Domain;
using UstaPlatform.Pricing;

namespace UstaPlatform.Pricing
{
    public class WeekendStrategyRule : IPricingRule
    {
        public string Name => "Hafta Sonu Strateji İndirimi";
        public int Priority => 15;

        public decimal Apply(WorkOrder order, decimal currentPrice)
        {
            var day = order.Tarih.DayOfWeek;
            var isWeekend = day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;

            // Hafta sonuysa %5 indirim uygula
            return isWeekend ? currentPrice * 0.95m : currentPrice;
        }
    }
}