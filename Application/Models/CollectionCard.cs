using System.ComponentModel.DataAnnotations;

namespace PokemonTCGApi.Application.Models
{
    public class CollectionCard
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CollectionId { get; set; }
        public Collection Collection { get; set; } = null!;

        public int CardId { get; set; }

      
        public Card Card { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
