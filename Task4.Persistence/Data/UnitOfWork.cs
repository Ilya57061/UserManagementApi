using Microsoft.EntityFrameworkCore;
using Task4.Application.Abstractions;

namespace Task4.Persistence.Data;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly PostgreDbContext _db;

    public UnitOfWork(PostgreDbContext db)
    {
        _db = db; 
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.SaveChangesAsync(cancellationToken);
    }
}