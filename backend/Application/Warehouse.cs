using Application.InMemoryService;
using Application.Interfaces;
using Domain.Entities;

namespace Application;

public class Warehouse
{
    private readonly IDbServices _dbService;

    public Warehouse(IDbServices dbService)
    {
        _dbService = dbService;
    }

    public async Task AddProduct(Product product)
    {
        //TODO: Validar la informacion que entra
        await _dbService.AddProductAsync(product);
    }

    public async Task UpdateProduct(Product product)
    {
        //TODO: Validar la informacion que entra
        await _dbService.UpdateProductAsync(product);
    }
}