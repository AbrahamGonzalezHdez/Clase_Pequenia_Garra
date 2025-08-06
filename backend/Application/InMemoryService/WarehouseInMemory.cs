using Domain.Entities;

namespace Application.InMemoryService;

public class WarehouseInMemory
{
    private List<Product> _products;
    
    public WarehouseInMemory()
    {
        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public bool RemoveProduct(int id)
    {
        var product = _products.Find(prod => prod.Id == id);
        if(product is not null)
            return _products.Remove(product);
        return false;
    }

    public List<Product> GetAllProducts()
    {
        return _products;
    }

    public Product? GetProductById(int id)
    {
        return _products.Find(prod => prod.Id == id);
    }

    public void PrintAllProductsReflection()
    {
        foreach (var product in _products)
        {
            var props = product.GetType().GetProperties();
            foreach (var prop in props)
            {
                Console.WriteLine($"{prop.Name}: {prop.GetValue(product)}");
            }
            Console.WriteLine();
        }
    }

    public void PrintAllProducts()
    {
        foreach (var product in _products)
        {
            Console.WriteLine();
            Console.WriteLine($"Id: {product.Id}");
            Console.WriteLine($"Name: {product.Name}");
            Console.WriteLine($"Price: {product.Price}");
            Console.WriteLine($"Description: {product.Description}");
            Console.WriteLine($"Code: {product.Code}");
            Console.WriteLine($"SKU: {product.SKU}");
            Console.WriteLine($"Category1: {product.Category}");
            Console.WriteLine($"Category2: {product.Category2}");
            Console.WriteLine($"Image Url: {product.ImageUrl}");
            Console.WriteLine();
        }
    }
}