
using UstaPlatform.Domain;

namespace UstaPlatform.Infrastructure;

public interface IUstaRepository
{
    IEnumerable<Usta> GetAll();
    void Add(Usta usta);
}

public sealed class InMemoryUstaRepository : IUstaRepository
{
    private readonly List<Usta> _items = new();
    public IEnumerable<Usta> GetAll() => _items;
    public void Add(Usta usta) => _items.Add(usta);
}

public interface IWorkOrderRepository
{
    void Add(WorkOrder order);
    IEnumerable<WorkOrder> GetByDate(DateOnly date);
}

public sealed class InMemoryWorkOrderRepository : IWorkOrderRepository
{
    private readonly List<WorkOrder> _items = new();
    public void Add(WorkOrder order) => _items.Add(order);
    public IEnumerable<WorkOrder> GetByDate(DateOnly date) => _items.Where(o => o.Tarih == date);
}