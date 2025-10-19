using Infrastructure.Models;

namespace Infrastructure.Interfaces;

public interface IProductManager
{
    bool SaveProduct(NewProduct newProduct);
    IEnumerable<Product> GetAllProducts();
}
