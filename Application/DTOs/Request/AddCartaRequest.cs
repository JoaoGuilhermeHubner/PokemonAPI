namespace PokemonTCGApi.Application.DTOs.Request
{
    public class AddCartaRequest
    {
        public Guid CollectionId { get; set; }
        public int CardId { get; set; }
        public int Quantity { get; set; }
    }
}
