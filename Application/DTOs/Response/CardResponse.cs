using PokemonTCGApi.Application.Models;

namespace PokemonTCGApi.Application.DTOs.Response
{
    public class CardResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Set { get; set; } = string.Empty;
        public Rarity Rarity { get; set; } 
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}
