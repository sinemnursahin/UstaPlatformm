
namespace UstaPlatform.Domain;

public sealed class Schedule
{
    private readonly Dictionary<DateOnly, List<WorkOrder>> _byDay = new();

    public List<WorkOrder> this[DateOnly gun]
    {
        get
        {
            if (!_byDay.TryGetValue(gun, out var list))
            {
                list = new List<WorkOrder>();
                _byDay[gun] = list;
            }
            return list;
        }
    }

    public void Add(WorkOrder order)
    {
        this[order.Tarih].Add(order);
    }

    public int GetWorkload(DateOnly gun) => this[gun].Count;
}