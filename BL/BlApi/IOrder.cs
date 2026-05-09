
using BO;

namespace BlApi;

public interface IOrder
{
     List<SaleInProdact> AddPoductToOrder(int id, int amount, Order ordet);
     void CalcTotalPriceForProduct(ProductInOrder product);
     void CalcTotalPrice(Order order);
     void DoOrder(Order order);
     void SearchSaleForProduct(ProductInOrder product, bool favorite);
}
