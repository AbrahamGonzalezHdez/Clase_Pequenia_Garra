using Domain.Entities;

namespace Application.Interfaces;

public interface IDbServices
{
    public Task<List<Product>> GetAllProductsAsync();
    public Task<List<Product>> GetAllProductsByCategories();
    public Task AddProductAsync(Product product);
    public Task UpdateProductAsync(Product product);
    public Task DeleteProductAsync(Product product);
}