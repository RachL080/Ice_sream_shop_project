
//namespace BO;

//public class Order
//{
//    public bool favorite { get; set; }
//    public List<ProductInOrder> products { get; set; }
//    public double finalPrice { get; set; }

//    //public override string ToString() => ToStringProperty();

//    public Order(bool favorite, List<ProductInOrder> products, double finalPrice)
//    {
//        this.favorite = favorite;
//        this.products = products;
//        this.finalPrice = finalPrice;
//    }
//    public Order()
//    {
//        favorite = false;
//        products = new List<ProductInOrder>();
//        finalPrice = 0;
//    }
//    public Order(bool IsFavoriteCustomer)
//    {
//        this.favorite = IsFavoriteCustomer;
//        products = new List<ProductInOrder>();
//        finalPrice = 0;
//    }
//}
namespace BO;

public class Order
{
    public int ID { get; set; } // מזהה ההזמנה
    public string? CustomerName { get; set; } // השדה שהיה חסר וגרם לשגיאה!
    public string? CustomerEmail { get; set; }
    public string? CustomerAddress { get; set; }
    public DateTime? OrderDate { get; set; }
    public bool favorite { get; set; }
    public List<ProductInOrder> products { get; set; }
    public double finalPrice { get; set; }

    public Order()
    {
        favorite = false;
        products = new List<ProductInOrder>();
        finalPrice = 0;
    }

    // קונסטרוקטור מורחב שיעזור לך במימוש
    public Order(int id, string name, bool isFavorite, List<ProductInOrder> orderProducts, double price)
    {
        this.ID = id;
        this.CustomerName = name;
        this.favorite = isFavorite;
        this.products = orderProducts;
        this.finalPrice = price;
    }
}