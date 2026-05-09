
namespace BlApi;

public interface IBl
{
    public ICastumer Custumer { get; }
    public ISale Sale { get; }
    public IProdact Prodact { get; }
    public IOrder Order { get; }
}

