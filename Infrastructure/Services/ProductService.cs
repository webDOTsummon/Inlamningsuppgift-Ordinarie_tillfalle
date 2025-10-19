using Infrastructure.Interfaces;
using Infrastructure.Models;

namespace Infrastructure.Services;

public class ProductService : IProductService
{
    private List<Product> _products = [];

    

    public bool AddToProducts(NewProduct createProduct)
    {
        if (createProduct == null)
            return false;

        if (string.IsNullOrWhiteSpace(createProduct.ProductName))
            return false;

        Product product = new()
        {
            ProductId = Guid.NewGuid().ToString(),
            ProductName = createProduct.ProductName,
            ProductPrice = createProduct.ProductPrice
        };

        try
        {
            _products.Add(product);
            return true;
        }
        catch { return false; }
        
    }

    public Product? GetProductById(string Id)
    {
        var product = _products.FirstOrDefault(x => x.ProductId == Id);
        return product;
    }

    public Product? GetProductByName(string Name)
    {
        var product = _products.FirstOrDefault(x => x.ProductName == Name);
        return product;
    }

    public Product? GetProductByPrice(decimal Price)
    {
        var product = _products.FirstOrDefault(x => x.ProductPrice == Price);
        return product;
    }

    public IEnumerable<Product> GetProductList()
    {
        return _products;
    }

    public void PopulateProductList(IEnumerable<Product> productObjects)
    {
        _products = productObjects.ToList();
    }
}
