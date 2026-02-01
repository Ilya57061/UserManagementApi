using MediatR;
using Task4.Application.Abstractions;

namespace Task4.Application.Core.Commands;

public sealed record DeleteUnverifiedUsersCommand() : IRequest<int>;

public sealed class DeleteUnverifiedUsersHandler : IRequestHandler<DeleteUnverifiedUsersCommand, int>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUnverifiedUsersHandler(IUserRepository users, IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(DeleteUnverifiedUsersCommand request, CancellationToken cancellationToken)
    {
        var affected = await _users.DeleteUnverifiedAsync(cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return affected;
    }
}
