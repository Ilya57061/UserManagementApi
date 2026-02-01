using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Task4.Application.Abstractions;
using Task4.Application.Common.Errors;
using Task4.Application.Options;
using Task4.Domain.Entities;

namespace Task4.Application.Core.Commands;

public sealed record RegisterUserCommand(string Name, string Email, string Password) : IRequest;

public sealed class RegisterUserHandler : IRequestHandler<RegisterUserCommand>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _hasher;
    private readonly IEmailQueue _emailQueue;
    private readonly IConfirmTokenService _confirmTokens;
    private readonly IOptions<AppOptions> _app;

    public RegisterUserHandler(
        IUserRepository users,
        IUnitOfWork unitOfWork,
        IPasswordHasher hasher,
        IEmailQueue emailQueue,
        IConfirmTokenService confirmTokens,
        IOptions<AppOptions> app)
    {
        _users = users;
        _unitOfWork = unitOfWork;
        _hasher = hasher;
        _emailQueue = emailQueue;
        _confirmTokens = confirmTokens;
        _app = app;
    }

    public async Task Handle(RegisterUserCommand request, CancellationToken ct)
    {
        var user = new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = _hasher.Hash(request.Password),
            Status = Domain.Enums.UserStatus.Unverified,
            RegisteredAt = DateTimeOffset.UtcNow
        };

        var rawToken = _confirmTokens.GenerateRawToken();
        _confirmTokens.SetUserToken(user, rawToken, DateTimeOffset.UtcNow.AddHours(24));

        await _users.AddAsync(user, ct);

        try
        {
            await _unitOfWork.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new AppException("EMAIL_NOT_UNIQUE", "E-mail is already registered.");
        }

        var baseUrl = (_app.Value.FrontendBaseUrl ?? "").Trim().TrimEnd('/');

        var link =
            $"{baseUrl}/confirm?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(rawToken)}";

        var messageBody =
 $"""
Hello, {user.Name}!

Thank you for registering in Task4 👋

To complete your registration, please confirm your email address by clicking the link below:

{link}

This link is valid for 24 hours.
If you didn’t create an account, just ignore this email.
""";

        await _emailQueue.EnqueueAsync(new EmailMessage(
            user.Email,
            "Confirm your email",
            messageBody
        ), ct);
    }
}