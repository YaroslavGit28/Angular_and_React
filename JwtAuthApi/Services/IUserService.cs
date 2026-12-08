using JwtAuthApi.Models;

namespace JwtAuthApi.Services;

public interface IUserService
{
    bool Register(RegisterRequest request);

    User? Authenticate(LoginRequest request);

    User? GetByEmail(string email);
}