using Infrastructure.Interfaces;
using Infrastructure.Models;

namespace Presentation;

public class MenuService(IProductManager productManager)
{
    private readonly IProductManager _productManager = productManager;
    
    private void MainMenu()
    {
        while (true)
        {
            Console.WriteLine("Welcome to the product list manager! Please enter a menu option." +
            "\n[1] Add a product to the list." +
            "\n[2] Show product list." +
            "\n[0] Exit program.");
            string menu = Console.ReadLine()!;

            switch(menu)
            {
                case "1":
                    Console.Clear();
                    AddProductOption();
                    break;

                case "2":
                    Console.Clear();
                    ViewProductListOption();
                    break;

                case "0":
                    break;

                default:
                    Console.Clear();
                    Console.WriteLine("Please enter a valid option.");
                    Console.ReadKey();
                    Console.Clear();
                    break;
            }
        }


    }

    private void AddProductOption()
    {
        var product = new NewProduct();

        Console.Write("Enter Product Name: ");
        var productName = Console.ReadLine();
        

        while (string.IsNullOrWhiteSpace(productName))
        {
            Console.WriteLine("You must enter a valid product name.");
            Console.Write("Enter Product Name: ");
            productName = Console.ReadLine()!;
        }
        product.ProductName = productName;

        bool pricePrompt = true;
        do
        {
            Console.Write("Enter Product Price: ");
            var productPrice = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(productPrice))
            {
                Console.WriteLine("You must enter a valid product price.");
                Console.Write("Enter Product Name: ");
                productPrice = Console.ReadLine()!;
            }
            try
            {
                product.ProductPrice = Convert.ToDecimal(productPrice);
                Console.Clear();
                pricePrompt = false;
            }
            catch
            {
                Console.Clear();
                Console.Write("You must enter a numerical value!");
                Console.ReadKey();
                Console.Clear();
            }
            
        } while (pricePrompt == true);



            var result = _productManager.SaveProduct(product);
        if (result)
            Console.WriteLine("Product was successfully added!");
        else
            Console.WriteLine("Something went wrong! Please try again later.");

        Console.ReadKey();
        Console.Clear();
    }


    private void ViewProductListOption()
    {
        var products = _productManager.GetAllProducts();

        Console.WriteLine("List of saved products." +
            "\n-----------------------------------------");
        

        foreach (var product in products)
        {
            Console.WriteLine($"{product.ProductName}");
            Console.WriteLine($"{product.ProductPrice}" + " SEK");
            Console.WriteLine("ID: " + $"{product.ProductId}");
            Console.WriteLine("");
        }

        Console.Write("Press any key to continue.");
        Console.ReadKey();
        Console.Clear();
    }

    public void Run()
    {
        MainMenu();
    }

}