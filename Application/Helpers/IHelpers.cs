using PokemonTCGApi.Application.DTOs.Request;

namespace PokemonTCGApi.Application.Helpers
{
    public interface IHelpers
    {
        Task CheckEmailAvailabilityAsync(string email);
    }
}
