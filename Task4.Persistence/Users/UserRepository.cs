using Microsoft.EntityFrameworkCore;
using Task4.Application.Abstractions;
using Task4.Domain.Entities;
using Task4.Domain.Enums;
using Task4.Persistence.Data;

namespace Task4.Persistence.Users;

public sealed class UserRepository : IUserRepository
{
    private const int DefaultPageSize = 20;

    private readonly PostgreDbContext _dbContext;

    public UserRepository(PostgreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetPagedSortedAsync(
      int page,
      int pageSize,
      string? search,
      CancellationToken cancellationToken)
    {
        var normalizedPage = page < 1 ? 1 : page;

        var baseQuery = ApplyFilters(_dbContext.Users.AsQueryable(), search);

        var totalCount = await baseQuery.CountAsync(cancellationToken);
        var normalizedPageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, totalCount == 0 ? DefaultPageSize : totalCount);

        var skip = (normalizedPage - 1) * normalizedPageSize;

        return await baseQuery
            .AsNoTracking()
            .OrderBy(u => u.LastLoginAt == null)
            .ThenByDescending(u => u.LastLoginAt)
            .ThenByDescending(u => u.RegisteredAt)
            .Skip(skip)
            .Take(normalizedPageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Users.CountAsync(cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
    }

    public async Task<int> TouchLastLoginAsync(int id, DateTimeOffset at, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .Where(u => u.Id == id)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(u => u.LastLoginAt, at),
                cancellationToken);
    }

    public async Task<int> BlockAsync(IEnumerable<int> ids, CancellationToken cancellationToken)
    {
        var users = await _dbContext.Users
            .Where(u => ids.Contains(u.Id))
            .ToListAsync(cancellationToken);

        foreach (var u in users)
        {
            u.Status = UserStatus.Blocked;
        }

        return users.Count;
    }

    public async Task<int> UnblockAsync(IEnumerable<int> ids, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .Where(u => ids.Contains(u.Id))
            .ExecuteUpdateAsync(
                    setters => setters.SetProperty(u => u.Status, u => UserStatus.Active),
                cancellationToken);
    }

    public async Task<int> DeleteAsync(IEnumerable<int> ids, CancellationToken cancellationToken)
    {

        return await _dbContext.Users
            .Where(u => ids.Contains(u.Id))
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<int> DeleteUnverifiedAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .Where(u => u.Status == UserStatus.Unverified)
            .ExecuteDeleteAsync(cancellationToken);
    }

    private IQueryable<User> ApplyFilters(IQueryable<User> query, string? search)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(u =>
                u.Name.Contains(s) ||
                u.Email.Contains(s) ||
                u.Status.ToString().Contains(s));
        }

        return query;
    }

}