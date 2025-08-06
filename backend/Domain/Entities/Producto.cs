using Domain.Dictionaries;
using Domain.Enums;

namespace Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public string ImageUrl { get; set; }
    public string Code { get; set; }
    public string SKU { get; set; }
    public Category1 Category { get; set; }
    public string Category2 { get; set; }
}