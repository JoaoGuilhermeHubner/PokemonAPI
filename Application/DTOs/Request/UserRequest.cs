using System.ComponentModel.DataAnnotations;

namespace PokemonTCGApi.Application.DTOs.Request
{
    public class UserRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
