namespace Products.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using Products.Application.Repositories;
using Products.Domain.Entities;
using Products.Infrastructure.Persistence;

public sealed class ProductRepository : IProductRepository
{
    private readonly ProductsDbContext _dbContext;

    public ProductRepository(ProductsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products.FindAsync([id], cancellationToken);
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products.ToListAsync(cancellationToken);
    }

    public async Task<List<Product>> GetByColourAsync(string colour, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .Where(p => p.Colour.ToLower() == colour.ToLower())
            .ToListAsync(cancellationToken);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _dbContext.Products.AddAsync(product, cancellationToken);
        return product;
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _dbContext.Products.Update(product);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products.FindAsync([id], cancellationToken);
        if (product != null)
        {
            _dbContext.Products.Remove(product);
        }
    }
}