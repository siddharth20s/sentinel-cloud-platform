
namespace OpsPulse.Api.Authentication;

public interface IUserService
{
    Task<DevUser?> ValidateCredentialsAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default);
}
