using Infrastructure.Interfaces;
using Infrastructure.Models;
using Infrastructure.Services;

namespace Infrastructure.Tests.Services;

public class ProductService_Tests
{
    [Fact]
    public void AddToProducts_ShouldReturnTrue_WhenProductIsAdded()
    {
        // arrange
        IProductService productService = new ProductService();
        NewProduct product = new NewProduct()
        {
            ProductName = "Beans",
            ProductPrice = 14.99M
        };

        // act
        bool result = productService.AddToProducts(product);

        // assert
        Assert.True(result);
    }
}
