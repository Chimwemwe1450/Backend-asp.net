
namespace AuthApi.Models;
public class CartDto



{
    public int UserId { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
}

public class CartItemDto
{
    public int ProductId { get; set; }
    public string Title { get; set; } = "";
    public double Price { get; set; }
    public int Quantity { get; set; }
}
