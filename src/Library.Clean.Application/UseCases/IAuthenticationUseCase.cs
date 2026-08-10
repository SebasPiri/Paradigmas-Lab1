using System.Threading.Tasks;
using Library.Clean.Application.DTO;

namespace Library.Clean.Application.UseCases;

public interface IAuthenticationUseCase
{
    Task<User?> AuthenticateAsync(string email, string password);
}
