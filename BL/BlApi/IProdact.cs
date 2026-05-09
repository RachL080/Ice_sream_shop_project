
using BO;
namespace BlApi;

public interface IProdact
{
    int Create(Prodact item);
    Prodact? Read(int id);
    Prodact? Read(Func<Prodact, bool> filter);
    IEnumerable<Prodact?> ReadAll(Func<Prodact, bool>? filter = null);
    void Update(Prodact item);
    void Delete(int id);
    //פונקציה שבודקת מוצר במבצע ולקוח מועדף
    void Chek(ProductInOrder p, bool isSpecial);
}
