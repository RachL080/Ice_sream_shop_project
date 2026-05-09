
using BlApi;
using static BO.Tools;

namespace BlImplementation;

internal class SailImplementation:ISale
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public int Create(BO.Sale item)
    {
        try
        {
            return _dal.sail.Create(item.ConvertSaleToDO());
        }
        catch (Exception e)
        {
            throw new Exception("שגיאה ביצירת מכירה", e);
        }
    }

    public void Delete(int id)
    {
        try
        {
            _dal.sail.Delete(id);
        }
        catch (Exception e)
        {
            throw new Exception();
        }
    }

    public BO.Sale? Read(int id)
    {
        try
        {
            return _dal.sail.Read(id).ConvertSaleToBO();
        }
        catch (Exception e)
        {

            throw new Exception();
        }
    }

    public BO.Sale? Read(Func<BO.Sale, bool> filter)
    {
        try
        {
            return _dal.sail.Read(s => filter(s.ConvertSaleToBO())).ConvertSaleToBO();


        }
        catch (Exception e)
        {
            throw new Exception();
        }
    }

    // חתימת הפונקציה חייבת להיות זהה ל-Interface
    public IEnumerable<BO.Sale?> ReadAll(Func<BO.Sale, bool>? filter = null)
    {
        // גישה ל-sail ב-DAL (שימי לב לאיות עם i כפי שמופיע ב-IDal שלך)
        var sales = _dal.sail.ReadAll().Select(doSale => doSale.ConvertSaleToBO());

        if (filter != null)
        {
            return sales.Where(filter!);
        }

        return sales;
    }

    public void Update(BO.Sale item)
    {
        try
        {
            _dal.sail.Update(item.ConvertSaleToDO());
        }
        catch (Exception e)
        {

            throw new Exception();
        }
    }
}
