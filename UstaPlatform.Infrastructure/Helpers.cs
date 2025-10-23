// UstaPlatform.Infrastructure/Helpers.cs
using System.Globalization;
using UstaPlatform.Domain;

namespace UstaPlatform.Infrastructure;

public static class Guard
{
    public static void NotNull<T>(T obj, string name)
    {
        if (obj is null) throw new ArgumentNullException(name);
    }
    public static void Positive(decimal value, string name)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(name, "Değer pozitif olmalı.");
    }
}

public static class MoneyFormatter
{
    public static string TryFormatTRY(decimal amount)
        => string.Format(new CultureInfo("tr-TR"), "{0:C}", amount);
}

public static class GeoHelper
{
    // Basit Manhattan mesafesi
    public static int Distance((int X, int Y) a, (int X, int Y) b)
        => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    // Naif rota oluşturma: mevcut duraktan en yakın komşuyu seç
    public static Route BuildNaiveRoute((int X, int Y) start, IEnumerable<(int X, int Y)> stops)
    {
        var route = new Route();
        var remaining = stops.ToList();
        var current = start;
        while (remaining.Count > 0)
        {
            var next = remaining.OrderBy(s => Distance(current, s)).First();
            route.Add(next.X, next.Y);
            remaining.Remove(next);
            current = next;
        }
        return route;
    }
}