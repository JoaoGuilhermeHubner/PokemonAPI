using System.Xml.Linq;

namespace PokemonTCGApi.Application.DTOs.Response
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public required string Username { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }

       

    }
}
