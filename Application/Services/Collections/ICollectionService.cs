using PokemonTCGApi.Application.Common;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.DTOs.Response;
using PokemonTCGApi.Application.Models;
using System.Security.Claims;

namespace PokemonTCGApi.Application.Services.Collections
{
    public interface ICollectionService
    {
        Task<Collection> CriarCollectionAsync(Guid userId);
        Task AddCartaAsync(AddCartaRequest request);
        Task<PaginacaoResultado<CollectionResponse>> BuscarColeçõesAsync(

            Guid userId, int page,
             int pageSize);
        
        Task<CollectionResponse?> GetByIdAsync(int collectionId);
        Task<bool> DeletarCollectionAsync(int collectionId);
        Task DeleteCartaAsync(AddCartaRequest request);


    }
}
