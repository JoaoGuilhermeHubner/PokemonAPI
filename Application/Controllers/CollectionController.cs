using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.Services.Collections;
using System.Collections.ObjectModel;

namespace PokemonTCGApi.Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollectionController : ControllerBase
    {
           
        private readonly ICollectionService _collectionService;

            public CollectionController(ICollectionService collectionService)
            {
                _collectionService = collectionService;
            }


        [HttpPost("{userId}")]
        public async Task<IActionResult> CriarCollectionAsync(Guid userId)
        {
            var collection = await _collectionService.CriarCollectionAsync(userId);
            return Ok(collection);
        }
        [HttpPost("add-carta")]
        public async Task<IActionResult> AdicionarCartaAsync(Guid collectionId, int cardId, int quantidade)
        {
            var request = new AddCartaRequest
            {
                CollectionId = collectionId,
                CardId = cardId,
                Quantity = quantidade
            };
            await _collectionService.AddCartaAsync(request);
            return Ok(request);//nao retorna nada, so confirma que a carta foi adicionada
            //assim nao guarda o addcarta em uma variavel, e sim retorna o proprio request, que tem as informacoes da carta adicionada
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            Guid userId, int page = 1, int pageSize = 10)
        {
            var resultado = await _collectionService.BuscarColeçõesAsync(userId, page, pageSize);

            return Ok(resultado);
        }
        [HttpGet("{collectionId}")]
        public async Task<IActionResult> GetByIdAsync(int collectionId)
        {
            var collection = await _collectionService.GetByIdAsync(collectionId);
            if (collection == null)
                return NotFound();

            return Ok(collection);
        }
        [HttpDelete("{collectionId}")]
        public async Task<IActionResult> DeletarCollectionAsync(int collectionId)
        {
            var success = await _collectionService.DeletarCollectionAsync(collectionId);
            if (!success)
                return NotFound();

            return Ok();
        }
        [HttpDelete("remove-carta")]
        public async Task<IActionResult> RemoverCartaAsync(Guid collectionId, int cardId, int quantidade)
        {
            var request = new AddCartaRequest
            {
                CollectionId = collectionId,
                CardId = cardId,
                Quantity = quantidade
            };
            await _collectionService.DeleteCartaAsync(request);
            return Ok(request);
        }
    }
}
