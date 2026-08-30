using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.Models;

namespace PokemonTCGApi.Application.Services.Users
{
    public interface IUserService
    {
        Task<User?> AdicionarUsuarioAsync(UserRequest request);

        Task<User?> GetById(Guid id);

        Task<User?> AtualizarUsernameAsync(Guid id, UserRequest request);
    }
}