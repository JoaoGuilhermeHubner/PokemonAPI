using PokemonTCGApi.Application.Models;
using System.ComponentModel.DataAnnotations;


namespace PokemonTCGApi.Application.DTOs.Request
{
    public class CardsRequest
    {
        [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
        public string Name { get; set; } = string.Empty;
      
        public decimal Price { get; set; }
        public string Set { get; set; } = string.Empty;

        public Rarity Rarity { get; set; } 
        public int Quantity { get; set; }

        [Required(ErrorMessage = "O campo 'Categoria' é obrigatório.")]
        public string Type { get; set; } = string.Empty;
    }
}
