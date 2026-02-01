using MediatR;
using Task4.Application.Abstractions;

namespace Task4.Application.Core.Commands;

public sealed record BlockUsersCommand(IReadOnlyList<int> Ids) : IRequest<int>;

public sealed class BlockUsersHandler : IRequestHandler<BlockUsersCommand, int>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public BlockUsersHandler(IUserRepository users, IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(BlockUsersCommand request, CancellationToken cancellationToken)
    {
        var affected = await _users.BlockAsync(request.Ids, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return affected;
    }
}