using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Task4.Application.Abstractions;
using Task4.Infrastructure.Options;

namespace Task4.Infrastructure.Email;

public sealed class GmailApiEmailSender : IEmailSender
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly SmtpOptions _opt;

    private string? _accessToken;
    private DateTimeOffset _accessTokenExpiresAt;

    public GmailApiEmailSender(IHttpClientFactory httpFactory, IOptions<SmtpOptions> opt)
    {
        _httpFactory = httpFactory;
        _opt = opt.Value;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (_opt.Gmail is null)
            throw new InvalidOperationException("Email:Gmail is not configured.");

        if (string.IsNullOrWhiteSpace(_opt.Gmail.ClientId) ||
            string.IsNullOrWhiteSpace(_opt.Gmail.ClientSecret) ||
            string.IsNullOrWhiteSpace(_opt.Gmail.RefreshToken))
            throw new InvalidOperationException("Email:Gmail credentials are missing (ClientId/ClientSecret/RefreshToken).");

        if (string.IsNullOrWhiteSpace(_opt.FromEmail))
            throw new InvalidOperationException("Email:FromEmail is not configured.");

        var token = await GetAccessTokenAsync(ct);

        var rfc2822 =
            $"To: {message.To}\r\n" +
            $"From: {_opt.FromName ?? "Task4"} <{_opt.FromEmail}>\r\n" +
            $"Subject: {message.Subject}\r\n" +
            $"Content-Type: text/plain; charset=\"UTF-8\"\r\n" +
            "\r\n" +
            message.Body;

        var raw = Base64UrlEncode(Encoding.UTF8.GetBytes(rfc2822));

        var http = _httpFactory.CreateClient();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var payload = JsonSerializer.Serialize(new { raw });

        using var resp = await http.PostAsync(
            "https://gmail.googleapis.com/gmail/v1/users/me/messages/send",
            new StringContent(payload, Encoding.UTF8, "application/json"),
            ct);

        var body = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"Gmail API send failed. Status={(int)resp.StatusCode}. Body={body}");
    }

    private async Task<string> GetAccessTokenAsync(CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(_accessToken) && DateTimeOffset.UtcNow < _accessTokenExpiresAt)
            return _accessToken;

        var http = _httpFactory.CreateClient();

        var form = new Dictionary<string, string>
        {
            ["client_id"] = _opt.Gmail!.ClientId,
            ["client_secret"] = _opt.Gmail!.ClientSecret,
            ["refresh_token"] = _opt.Gmail!.RefreshToken,
            ["grant_type"] = "refresh_token",
        };

        using var resp = await http.PostAsync(
            "https://oauth2.googleapis.com/token",
            new FormUrlEncodedContent(form),
            ct);

        var json = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"Token refresh failed. Status={(int)resp.StatusCode}. Body={json}");

        using var doc = JsonDocument.Parse(json);
        _accessToken = doc.RootElement.GetProperty("access_token").GetString();

        var expiresIn = doc.RootElement.TryGetProperty("expires_in", out var exp)
            ? exp.GetInt32()
            : 3600;

        _accessTokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(60, expiresIn - 60));

        if (string.IsNullOrWhiteSpace(_accessToken))
            throw new InvalidOperationException("Token refresh returned empty access_token.");

        return _accessToken!;
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}