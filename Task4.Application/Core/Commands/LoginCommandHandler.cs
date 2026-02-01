using MediatR;
using Task4.Application.Abstractions;
using Task4.Application.Common.Errors;
using Task4.Domain.Enums;

namespace Task4.Application.Core.Commands;

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

public sealed record LoginResult(string AccessToken);

public sealed class LoginHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly IUnitOfWork _unitOfWork;

    public LoginHandler(IUserRepository users, IPasswordHasher hasher, ITokenService tokens, IUnitOfWork unitOfWork)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct) ?? throw new AppException("INVALID_CREDENTIALS", "The email or password you entered is incorrect.");

        if (user.Status == UserStatus.Blocked)
            throw new AppException("USER_BLOCKED", "User is blocked.");

        if (!_hasher.Verify(user.PasswordHash, request.Password))
            throw new AppException("INVALID_CREDENTIALS", "The email or password you entered is incorrect.");

        await _users.TouchLastLoginAsync(user.Id, DateTimeOffset.UtcNow, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var token = _tokens.CreateAccessToken(user);

        return new LoginResult(token);
    }
}