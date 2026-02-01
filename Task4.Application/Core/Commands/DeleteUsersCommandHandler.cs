using MediatR;
using Task4.Application.Abstractions;

namespace Task4.Application.Core.Commands;

public sealed record DeleteUsersCommand(IReadOnlyList<int> Ids) : IRequest<int>;

public sealed class DeleteUsersHandler : IRequestHandler<DeleteUsersCommand, int>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUsersHandler(IUserRepository users, IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(DeleteUsersCommand request, CancellationToken cancellationToken)
    {
        var affected = await _users.DeleteAsync(request.Ids, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return affected;
    }
}
