using SqlTasks.Application.Abstractions;
using SqlTasks.Application.Common;
using SqlTasks.Application.Models;
using SqlTasks.Domain.Repositories;

namespace SqlTasks.Application.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly TokenService _tokens;

    public AuthService(IUserRepository users, IPasswordHasher passwordHasher, TokenService tokens)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokens = tokens;
    }

    public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (username.Length == 0 || password.Length == 0)
        {
            throw new AppException(400, "Введите логин и пароль.");
        }

        if (username.Length > 45)
        {
            throw new AppException(400, "Логин не должен быть длиннее 45 символов.");
        }

        var user = await _users.GetByUsernameAsync(username, cancellationToken);
        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash))
        {
            throw new AppException(401, "Неверный логин или пароль.");
        }

        var token = _tokens.Issue(user.Id, user.Username);
        return new LoginResult(token, user.Username);
    }

    public void Logout(string token) => _tokens.Revoke(token);

    public AuthSession? GetSession(string token) => _tokens.Validate(token);
}
