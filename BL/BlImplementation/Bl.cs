using BlApi;
using Tools;

namespace BlImplementation;

internal class Bl:IBl
{
    public ICastumer Custumer => new CastumerImplemantion();
    public ISale Sale => new SailImplementation();
    public IProdact Prodact => new ProductImlemetation();
    public IOrder Order => new OrderImplementation();
    public Bl()
    {
        LogManeger.CleanLog();
    }
}
