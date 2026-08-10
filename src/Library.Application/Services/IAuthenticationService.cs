using System.Threading.Tasks;
using Library.Application.DTO;

namespace Library.Application.Services;

public interface IAuthenticationService
{
    Task<User?> AuthenticateAsync(string email, string password);
}