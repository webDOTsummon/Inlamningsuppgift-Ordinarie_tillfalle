using Infrastructure.Interfaces;
using Infrastructure.Models;

namespace Infrastructure.Managers;

public class ProductManager(IProductService productService, IFileService fileService) : IProductManager
{
    private readonly IProductService _productService = productService;
    private readonly IFileService _fileService = fileService;
    public IEnumerable<Product> GetAllProducts()
    {
        var data = _fileService.LoadFromFile<IEnumerable<Product>>();
        if (data != null)
            _productService.PopulateProductList(data);

        var productList = _productService.GetProductList();
        return productList;
    }

    public bool SaveProduct(NewProduct productCreateRequest)
    {
        var add_success = _productService.AddToProducts(productCreateRequest);
        if (add_success)
        {
            var products = _productService.GetProductList();

            var save_result = _fileService.SaveToFile<IEnumerable<Product>>(products);
            return save_result;
        }

        return false;
    }
}
