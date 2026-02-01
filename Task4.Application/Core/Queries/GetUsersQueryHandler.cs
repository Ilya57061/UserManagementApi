using MediatR;
using Task4.Application.Abstractions;

namespace Task4.Application.Core.Queries;

public sealed record GetUsersQuery(int Page = 1, int PageSize = 20, string? Search = "") : IRequest<GetUsersResult>;

public sealed record UserRowDto(int Id, string Name, string Email, DateTimeOffset? LastLoginAt, string Status);

public sealed record GetUsersResult(int Total, IReadOnlyList<UserRowDto> Items);

public sealed class GetUsersHandler : IRequestHandler<GetUsersQuery, GetUsersResult>
{
    private readonly IUserRepository _users;

    public GetUsersHandler(IUserRepository users)
    {
        _users = users;
    }

    public async Task<GetUsersResult> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var items = await _users.GetPagedSortedAsync(request.Page, request.PageSize, request.Search, cancellationToken);
        var total = await _users.CountAsync(cancellationToken);

        var dto = items
            .Select(u => new UserRowDto(
                u.Id,
                u.Name,
                u.Email,
                u.LastLoginAt,
                u.Status.ToString()))
            .ToList();

        return new GetUsersResult(total, dto);
    }
}
