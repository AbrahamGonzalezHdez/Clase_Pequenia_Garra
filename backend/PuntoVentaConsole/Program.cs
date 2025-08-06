using Application.InMemoryService;
using Domain.Dictionaries;
using Domain.Entities;
using Domain.Enums;

namespace PuntoVentaConsole;


public static class Program
{
    static void Main(string[] args)
    {
        var warehouse = new WarehouseInMemory();
        var data = warehouse.GetAllProducts();
        Console.WriteLine($"El numero de elementos al iniciar es: {data.Count}");
        var prod1 = new Product
        {
            Id = 1,
            Name = "Producto1",
            Description = "Descripcion 1",
            Price = 123.45,
            ImageUrl = "URL1",
            Code = "Code1" ,
            SKU = "SKU1",
            Category = Category1.Ninguno,
            Category2 = Category2.Elements[1]
        };
        
        var prod2 = new Product
        {
            Id = 2,
            Name = "Producto2",
            Description = "Descripcion 2",
            Price = 987.65,
            ImageUrl = "URL2",
            Code = "Code2" ,
            SKU = "SKU2",
            Category = Category1.Gato,
            Category2 = Category2.Elements[2]
        };
        
        var prod3 = new Product
        {
            Id = 3,
            Name = "Producto3",
            Description = "Descripcion 3",
            Price = 456.98,
            ImageUrl = "URL3",
            Code = "Code3" ,
            SKU = "SKU3",
            Category = Category1.Perro,
            Category2 = Category2.Elements[3]
        };
        
        
        warehouse.AddProduct(prod1);
        warehouse.AddProduct(prod2);
        warehouse.AddProduct(prod3);
        
        warehouse.PrintAllProducts();
        //warehouse.PrintAllProductsReflection();

    }
}
