using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.DTOs.Response;
using PokemonTCGApi.Application.Models;

namespace PokemonTCGApi.Application.Authentication.Services
{
    public interface IAuthUserService
    {
        Task<User?> RegistrarAsync(UserRequest request);
        
        Task <LoginResponse> LoginUser(LoginRequest request);
    }
}
