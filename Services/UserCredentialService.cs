namespace BookApi.Services;

public class UserCredentialService : IUserCredentialService
{
    private static readonly Dictionary<string, string> _users = new(StringComparer.Ordinal)
    {
        { "admin", "password123" },
        { "user", "userpass" }
    };

    public bool ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return false;

        return _users.TryGetValue(username, out var storedPassword)
            && storedPassword == password;
    }
}
