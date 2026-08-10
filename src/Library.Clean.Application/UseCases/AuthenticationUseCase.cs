using System.Threading.Tasks;
using Library.Clean.Application.DTO;

namespace Library.Clean.Application.UseCases;

public class AuthenticationUseCase : IAuthenticationUseCase
{
    public Task<User?> AuthenticateAsync(string email, string password)
    {
        if (email == "admin" && password == "1234")
        {
            return Task.FromResult<User?>(new User { Id = 1, Email = email, Password = password, Role = "admin" });
        }

        return Task.FromResult<User?>(null);
    }
}
