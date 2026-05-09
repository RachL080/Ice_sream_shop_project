
using BO;
using BlApi;

namespace BlImplementation;

internal class CastumerImplemantion : ICastumer
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public int Create(Castumer item)
    {
        try
        {
            return _dal.castumer.Create(item.ConvertToCustomerDO());
        }
        catch(Exception e)
        {
            throw new Exception();
        }
    }
    public void Delete(int id)
    {
        try
        {
            _dal.castumer.Delete(id);
        }
        catch (Exception e)
        {
            throw new Exception();
        }
    }
    public bool IsCustomerExist(int customerId)
    {
        try
        {
            _dal.castumer.Read(customerId);
            return true;
        }
        catch ( Exception e)
        {
            return false;
        }
    }
    public Castumer? Read(int id)
    {
        try
        {
            return _dal.castumer.Read(id).ConvertCustomerToBO();
        }
        catch (Exception e)
        {
            throw new Exception("");
        }
    }

    public Castumer? Read(Func<Castumer, bool> filter)
    {
        return ReadAll().FirstOrDefault(filter!);
    }

    //public IEnumerable<Castumer?> ReadAll(Func<Castumer, bool>? filter = null)
    //{
    //    // המרת הנתונים מה-DAL ל-BO
    //    var sales = _dal.sail.ReadAll().Select(doSale => doSale.ConvertSaleToBO());

    //    if (filter != null)
    //    {
    //        // עכשיו ה-filter מתאים לסוג האובייקטים ב-sales
    //        return sales.Where(filter!);
    //    }

    //    return sales;
    //}

    //public IEnumerable<BO.Castumer?> ReadAll(Func<BO.Castumer, bool>? filter = null)
    //{
    //    // ודאי שכתוב פה castumer ולא sail!
    //    var customers = _dal.castumer.ReadAll().Select(doCust => doCust.ConvertCustomerToBO());

    //    if (filter != null)
    //    {
    //        // ודאי שה-filter כאן הוא של לקוחות
    //        return customers.Where(filter!);
    //    }

    //    return customers;
    //}
    public IEnumerable<BO.Castumer?> ReadAll(Func<BO.Castumer, bool>? filter = null)
    {
        // תיקון: פנייה ל-castumer ב-DAL ולא ל-sail
        var customers = _dal.castumer.ReadAll().Select(doCust => doCust.ConvertCustomerToBO());

        if (filter != null)
        {
            // תיקון: שימוש בפילטר של לקוחות על רשימת לקוחות
            return customers.Where(filter!);
        }

        return customers;
    }
    public void Update(Castumer item)
    {
        try
        {
            _dal.castumer.Update(item.ConvertToCustomerDO());
        }
        catch (Exception e)
        {
            // מומלץ לזרוק שגיאה מפורטת יותר בהמשך
            throw new Exception("Failed to update customer", e);
        }
    }
}
