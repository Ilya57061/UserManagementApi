using MediatR;
using Task4.Application.Abstractions;
using Task4.Application.Common.Errors;
using Task4.Domain.Enums;

namespace Task4.Application.Core.Commands;

public sealed record ConfirmEmailCommand(string Email, string Token) : IRequest;

public sealed class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfirmTokenService _confirmTokens;

    public ConfirmEmailHandler(IUserRepository users, IUnitOfWork unitOfWork, IConfirmTokenService confirmTokens)
    {
        _users = users;
        _unitOfWork = unitOfWork;
        _confirmTokens = confirmTokens;
    }

    public async Task Handle(ConfirmEmailCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct)
            ?? throw new AppException("NOT_FOUND", "User not found.");

        if (user.Status != UserStatus.Unverified)
            return;

        if (!_confirmTokens.Validate(user, request.Token))
            throw new AppException("INVALID_TOKEN", "Token is invalid or expired.");

        user.Status = UserStatus.Active;
        user.EmailConfirmTokenHash = null;
        user.EmailConfirmTokenExpiresAt = null;

        await _unitOfWork.SaveChangesAsync(ct);
    }

}