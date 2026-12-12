using System.Collections.Concurrent;

namespace WebServer;

internal sealed class TokenStore
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _tokens = new();
    private readonly TimeSpan _lifetime;

    public TokenStore(TimeSpan lifetime)
    {
        _lifetime = lifetime;
    }

    public string Issue(string login)
    {
        string token = Guid.NewGuid().ToString("N");
        _tokens[token] = DateTimeOffset.UtcNow.Add(_lifetime);
        return token;
    }

    public bool IsValid(string token)
    {
        if (!_tokens.TryGetValue(token, out DateTimeOffset expires))
        {
            return false;
        }

        if (expires <= DateTimeOffset.UtcNow)
        {
            _tokens.TryRemove(token, out _);
            return false;
        }

        return true;
    }

    public void Revoke(string token)
    {
        _tokens.TryRemove(token, out _);
    }
}
