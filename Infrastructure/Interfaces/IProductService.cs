using Infrastructure.Models;

namespace Infrastructure.Interfaces;

public interface IProductService
{
    bool AddToProducts(NewProduct createProduct);
    IEnumerable<Product> GetProductList();
    Product? GetProductById(string productId);
    Product? GetProductByName(string productName);
    Product? GetProductByPrice(decimal productPrice);
    void PopulateProductList(IEnumerable<Product> productObjects);
}
