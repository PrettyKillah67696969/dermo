using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace SqlTasks.Application.Services;

public record AuthSession(int UserId, string Username, DateTime ExpiresAt);

public class TokenService
{
    private readonly ConcurrentDictionary<string, AuthSession> _sessions = new();
    private readonly TimeSpan _lifetime;

    public TokenService(TimeSpan? lifetime = null)
    {
        _lifetime = lifetime ?? TimeSpan.FromHours(8);
    }

    public string Issue(int userId, string username)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');

        _sessions[token] = new AuthSession(userId, username, DateTime.UtcNow.Add(_lifetime));
        CleanupExpired();
        return token;
    }

    public AuthSession? Validate(string token)
    {
        if (!_sessions.TryGetValue(token, out var session))
        {
            return null;
        }

        if (session.ExpiresAt <= DateTime.UtcNow)
        {
            _sessions.TryRemove(token, out _);
            return null;
        }

        return session;
    }

    public void Revoke(string token) => _sessions.TryRemove(token, out _);

    private void CleanupExpired()
    {
        var now = DateTime.UtcNow;
        foreach (var pair in _sessions.Where(pair => pair.Value.ExpiresAt <= now))
        {
            _sessions.TryRemove(pair.Key, out _);
        }
    }
}
