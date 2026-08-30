namespace PokemonTCGApi.Application.Models
{
    public class Collection
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public required Guid UserId { get; set; }
        public User? User { get; set; }

        public List<CollectionCard> CollectionCards { get; set; } = null!;

       
    }
}
