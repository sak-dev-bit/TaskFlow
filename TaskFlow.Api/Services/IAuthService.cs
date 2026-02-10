using System.Threading.Tasks;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(LoginRequest request);
        Task<AuthResponse?> RegisterAsync(RegisterRequest request);
        Task<User?> GetUserByEmailAsync(string email);
    }
}
