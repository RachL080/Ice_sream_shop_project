
namespace BlApi;

public interface ICastumer
{
    int Create(BO.Castumer item);
    BO.Castumer? Read(int id);
    BO.Castumer? Read(Func<BO.Castumer, bool> filter);
    IEnumerable<BO.Castumer?> ReadAll(Func<BO.Castumer, bool>? filter = null);
    void Update(BO.Castumer item);
    void Delete(int id);
    public bool IsCustomerExist(int customerId);
}

