namespace BookApi.Services;

public interface IUserCredentialService
{
    bool ValidateCredentials(string username, string password);
}
