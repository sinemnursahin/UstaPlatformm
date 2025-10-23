using System.Reflection;
using UstaPlatform.Domain;

namespace UstaPlatform.Pricing;

public sealed class PricingEngine
{
    private readonly List<IPricingRule> _rules;

    public PricingEngine(IEnumerable<IPricingRule> pricingRules)
    {
        _rules = pricingRules.ToList();
    }

    //  Program.cs'den erişebilmek için Rules property’si
    public IEnumerable<IPricingRule> Rules => _rules;

    // Plug-in DLL'leri yükleyen metot
    public void LoadPlugins(string folderPath)
    {
        if (!Directory.Exists(folderPath)) return;

        var asmFiles = Directory.GetFiles(folderPath, "*.dll", SearchOption.TopDirectoryOnly);
        foreach (var asmFile in asmFiles)
        {
            var asm = Assembly.LoadFrom(asmFile);
            foreach (var type in asm.GetTypes())
            {
                if (typeof(IPricingRule).IsAssignableFrom(type) && Activator.CreateInstance(type) is IPricingRule rule)
                {
                    _rules.Add(rule);
                }
            }
        }
    }

    // Fiyat hesaplama
    public decimal Calculate(WorkOrder order)
    {
        decimal price = order.TemelUcret;
        foreach (var rule in _rules.OrderBy(r => r.Priority))
        {
            price = rule.Apply(order, price);
        }
        return price;
    }
}
