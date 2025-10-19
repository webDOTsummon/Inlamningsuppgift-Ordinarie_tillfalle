namespace Infrastructure.Models;

public class Product
{
    public string ProductId { get; set; } = null!;
    public string ProductName { get; set; } = null!;
    public decimal ProductPrice { get; set; } = 0!;
}
