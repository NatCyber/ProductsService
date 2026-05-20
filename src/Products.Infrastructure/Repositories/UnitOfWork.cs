namespace Products.Infrastructure.Repositories;

using Products.Application.Repositories;
using Products.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ProductsDbContext _dbContext;

    public UnitOfWork(ProductsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}