using PokemonTCGApi.Application.Models;

namespace PokemonTCGApi.Application.JWT.Services
{
    public interface IJWTService
    {
        Task<string> GerarTokenAsync(User user);
    }
}
