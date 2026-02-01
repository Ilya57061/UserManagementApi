using MediatR;
using Task4.Application.Abstractions;

namespace Task4.Application.Core.Commands;

public sealed record UnblockUsersCommand(IReadOnlyList<int> Ids) : IRequest<int>;

public sealed class UnblockUsersHandler : IRequestHandler<UnblockUsersCommand, int>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public UnblockUsersHandler(IUserRepository users, IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(UnblockUsersCommand request, CancellationToken cancellationToken)
    {
        var affected = await _users.UnblockAsync(request.Ids, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return affected;
    }
}
