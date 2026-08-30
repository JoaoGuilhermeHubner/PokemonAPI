using Microsoft.AspNetCore.Mvc;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.Services.Cards;

namespace PokemonTCGApi.Application.Controllers
{
    [Route("cartas")]
    [ApiController]
    public class CartasController : ControllerBase
    {
        private readonly ICardsService _cardsService;

        public CartasController(ICardsService cardsService)
        {
            _cardsService = cardsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            string? nome, string? tipo, string? set, string? raridade,
            decimal? precoMax, decimal? precoMin, int page = 1, int pageSize = 10)
        {
            var resultado = await _cardsService.BuscarCartasAsync(
                nome, tipo, set, raridade, precoMin, precoMax, page, pageSize);

            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CardsRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var carta = await _cardsService.AdicionarCartasAsync(request);

            return CreatedAtAction(nameof(GetById), new { id = carta.Id }, carta);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deletado = await _cardsService.DeletarCartaAsync(id);

            if (!deletado)
                return NotFound();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, CardsRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var carta = await _cardsService.AtualizarCartaAsync(id, request);

            if (carta == null)
                return NotFound();

            return Ok(carta);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var carta = await _cardsService.GetByIdAsync(id);

            if (carta == null)
                return NotFound();

            return Ok(carta);
        }
    }

}