using Microsoft.EntityFrameworkCore;
using Smart360.Api.Data;
using Smart360.Api.Dtos;

namespace Smart360.Api.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
}

public class ProductService : IProductService
{
    private readonly Smart360DbContext _db;

    public ProductService(Smart360DbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _db.Products.AsNoTracking().OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync();
        return products
            .Select(p => new ProductDto(p.Id, p.Name, p.Code, p.Category, p.Description, p.Source, p.IsVerified))
            .ToList();
    }
}
