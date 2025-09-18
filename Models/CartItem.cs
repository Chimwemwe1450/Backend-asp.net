

namespace AuthApi.Models;
public class CartItem


{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Title { get; set; } = "";
    public double Price { get; set; }
    public int Quantity { get; set; }

    public int UserId { get; set; }  
}
