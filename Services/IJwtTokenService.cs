namespace BookApi.Services;

public interface IJwtTokenService
{
    string GenerateToken(string username);
    DateTime GetExpiry();
}
