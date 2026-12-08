using BCrypt.Net;
using JwtAuthApi.Models;

namespace JwtAuthApi.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = new();

    public bool Register(RegisterRequest request)
    {
        if (_users.Any(x => x.Email == request.Email))
            return false;

        _users.Add(new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        });

        return true;
    }

    public User? Authenticate(LoginRequest request)
    {
        var user = _users.FirstOrDefault(x => x.Email == request.Email);

        if (user == null)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        return user;
    }

    public User? GetByEmail(string email)
    {
        return _users.FirstOrDefault(x => x.Email == email);
    }
}