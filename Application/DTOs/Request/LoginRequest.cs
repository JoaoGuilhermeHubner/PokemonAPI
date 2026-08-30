using System.ComponentModel.DataAnnotations;

namespace PokemonTCGApi.Application.DTOs.Request
{
    public class LoginRequest
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
