
using BO;
using BlApi;
using System.Linq;

namespace BlImplementation;
////פונקציה שבודקת מוצר במבצע ולקוח מועדף
//void Chek(ProductInOrder p, bool isSpecial);
internal class ProductImlemetation : IProdact 
{
    private DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(Prodact item)
    {
        try
        {
            return _dal.product.Create(item.ConvertProductToDO());
        }
        catch (Exception e)
        {

            throw new Exception();
        }
    }
    public Prodact? Read(int id)
    {

        try
        {
            return _dal.product.Read(id).ConvertProductToBO();
        }
        catch (Exception e)
        {

            throw new Exception();
        }
    }
    public Prodact? Read(Func<Prodact, bool> filter)
    {
        try
        {
            return _dal.product.Read(p => filter(p.ConvertProductToBO())).ConvertProductToBO();


        }
        catch (Exception e)
        {
            throw new Exception();
        }
    }
    public IEnumerable<Prodact?> ReadAll(Func<Prodact, bool>? filter = null)
    {
        try
        {
            var products = _dal.product.ReadAll()
                .Select(p => p.ConversDoProductToBoProductWithId());

            if (filter != null)
            {
                return products.Where(filter);
            }

            return products;
        }
        catch (Exception e)
        {
            throw new Exception("שגיאה בשליפת המוצרים", e);
        }
    }
    public void Update(Prodact item)
    {

        try
        {
            _dal.product.Update(item.ConvertProductToDO());
        }
        catch (Exception e)
        {

            throw new Exception();
        }
    }
    public void Delete(int id)
    {
        try
        {
            _dal.product.Delete(id);
        }
        catch (Exception e)
        {
            throw new Exception();
        }
    }
    public void Chek(ProductInOrder p, bool isSpecial)
    {

    }
    //public void UpdateValidSalesForProduct(int code, bool isFavorite)
    //{
    //    throw new NotImplementedException();
    //}
}
