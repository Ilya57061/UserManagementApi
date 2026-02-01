using Task4.Domain.Entities;

namespace Task4.Application.Abstractions
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id, CancellationToken ct);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct);

        Task<IReadOnlyList<User>> GetPagedSortedAsync(int page, int pageSize, string? search, CancellationToken ct);

        Task<int> CountAsync(CancellationToken ct);

        Task AddAsync(User user, CancellationToken ct);

        Task<int> BlockAsync(IEnumerable<int> ids, CancellationToken ct);
        Task<int> UnblockAsync(IEnumerable<int> ids, CancellationToken ct);
        Task<int> DeleteAsync(IEnumerable<int> ids, CancellationToken ct);
        Task<int> DeleteUnverifiedAsync(CancellationToken ct);

        Task<int> TouchLastLoginAsync(int id, DateTimeOffset at, CancellationToken ct);
    }
}