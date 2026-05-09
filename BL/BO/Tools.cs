
using System.Reflection;
using System.Collections;

namespace BO;

internal static class Tools
{
    public static string ToStringProperty<T>(this T obj)
    {
        if (obj == null) return "null";
        Type type = typeof(T);
        PropertyInfo[] properties = type.GetProperties();
        List<string> propertyStrings = new List<string>();

        foreach (var property in properties)
        {
            object value = property.GetValue(obj);
            if (value != null)
            {
                    List<string> items = new List<string>();
                foreach (var item in (IEnumerable)value)
                {
                    items.Add(item?.ToString());
                }
                propertyStrings.Add($"{property.Name}: [{string.Join(", ", items)}]");
            }
            else
            {
                propertyStrings.Add($"{property.Name}: {value?.ToString()}");
            }
        }
        return string.Join(", ", propertyStrings);
    }

    // --- המרות לקוח (Castumer) ---
    public static BO.Castumer ConvertCustomerToBO(this DO.Castumer customer)
    {
        // ב-DO זה: CastumerId, name, street, numCall
        return new BO.Castumer(customer.CastumerId, customer.name, customer.street, customer.numCall);
    }

    public static DO.Castumer ConvertToCustomerDO(this BO.Castumer customer)
    {
        return new DO.Castumer(customer.id, customer.name, customer.adress , customer.phone);
    }

    // --- המרות מכירה/מבצע (Sail) ---
    public static BO.Sale ConvertSaleToBO(this DO.Sale sale)
    {
        // ב-DO זה: SailId, idProduct, count, PriceSail, CastumerSail, startDate, FinishDate
        return new BO.Sale(sale.SailId, sale.productId, sale.RequiredAmount, sale.salePrice, sale.onlyClub, sale.beginSale, sale.endSale);
    }

    public static DO.Sale ConvertSaleToDO(this BO.Sale sale)
    {
        return new DO.Sale(sale.Id, sale.ProductId, sale.RequiredAmount, (int)sale.SalePrice, sale.OnlyClub, sale.BeginSale, sale.EndSale ?? DateTime.MaxValue);
    }

    // --- המרות מוצר (Prodact) ---
    public static BO.Prodact ConvertProductToBO(this DO.Prodact product)
    {
        // ב-DO קראת לזה: ProductId, name, category, price, stok
        return new BO.Prodact(product.ProductId, product.name, (BO.category)product.category, product.price, 0);
    }

    public static DO.Prodact ConvertProductToDO(this BO.Prodact product)
    {
        // וודאי שהמחלקה ב-DO מאוייתת Prodact (עם א')
        return new DO.Prodact(product.id, product.productName, (DO.category)product.productCategory, (int)product.price, product.amount);
    }
    public static BO.Prodact ConversDoProductToBoProductWithId(this DO.Prodact product)
    {
        return new BO.Prodact(product.ProductId, product.name, (BO.category)product.category, product.price, product.amount);
    }

    public static BO.SaleInProdact ConvertSaleToProductInsale(DO.Sale sale)
    {
        return new BO.SaleInProdact(sale.SailId, sale.RequiredAmount, sale.salePrice, !sale.onlyClub);
    }
}