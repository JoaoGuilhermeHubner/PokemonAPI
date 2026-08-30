namespace PokemonTCGApi.Application.DTOs.Response
{
    public class CollectionResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public List<CardResponse> Cards { get; set; }
    }
}
