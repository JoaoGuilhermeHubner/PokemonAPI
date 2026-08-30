namespace PokemonTCGApi.Application.Common
{
    public class PaginacaoResultado<T>
    {
        public IEnumerable<T> Itens { get; set; } = new List<T>();
        public int page { get; set; }
        public int pageSize { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPages =>
            pageSize == 0 ? 0 :
            (int)Math.Ceiling((double)TotalRegistros / pageSize);
    }
}
