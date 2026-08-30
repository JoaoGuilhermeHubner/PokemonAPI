using PokemonTCGApi.Application.Common;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.DTOs.Response;
using PokemonTCGApi.Application.Models;

namespace PokemonTCGApi.Application.Services.Cards


   
{
   public interface ICardsService
{
        Task<Card> AdicionarCartasAsync(CardsRequest request);
        Task<Card?> AtualizarCartaAsync(int id, CardsRequest request);
        Task<PaginacaoResultado<CardResponse>> BuscarCartasAsync(
        string? name,
        string? type,
        string? set,
        Rarity? rarity,
        decimal? priceMin,
        decimal? priceMax,
        int page,
        int pageSize);
        Task<bool> DeletarCartaAsync(int id);
        Task<CardResponse?> GetByIdAsync(int id);
    }
}
