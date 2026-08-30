using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using PokemonTCGApi.Application.Common;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.DTOs.Response;
using PokemonTCGApi.Application.Models;
using PokemonTCGApi.Infrastructure.Data;

namespace PokemonTCGApi.Application.Services.Cards
{
    public class CardsService : ICardsService
    {
        private readonly AppDbContext _context;
        public CardsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PaginacaoResultado<CardResponse>> BuscarCartasAsync(
            string? name,
            string? type,
            string? set,
            Rarity? rarity,
            decimal? priceMin,
            decimal? priceMax,
            int page,
            int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            var query = _context.Cards.AsQueryable();
            if (!string.IsNullOrEmpty(name))
                query = query.Where(c => EF.Functions.Like(c.Name, $"%{name}%"));

            if (!string.IsNullOrEmpty(type))
                query = query.Where(c => EF.Functions.Like(c.Type, $"%{type}%"));

            if (!string.IsNullOrEmpty(set))
                query = query.Where(c => EF.Functions.Like(c.Set, $"%{set}%"));

            if (rarity != null)
                query = query.Where(c => c.Rarity == rarity);

            if (priceMin != null)
                query = query.Where(c => c.Price >= priceMin);

            if (priceMax != null)
                query = query.Where(c => c.Price <= priceMax);

            int totalRegistros = await query.CountAsync();
            var cartas = await query
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
           
            var response = cartas.Select(c => new CardResponse
            {
               
                Name = c.Name,
                Price = c.Price,
                Quantity = c.Quantity,
                Type = c.Type,
                Set = c.Set,
                Rarity = c.Rarity
            }).ToList();


            return new PaginacaoResultado<CardResponse>
            {
                Itens = (IEnumerable<CardResponse>)cartas,
                TotalRegistros = totalRegistros,
                page = page,
                pageSize = pageSize
            };
        }
        public async Task<Card> AdicionarCartasAsync(CardsRequest request)
        {
            var card = new Card
            {
                Name = request.Name,
                Price = request.Price,
                Quantity = request.Quantity,
                Type = request.Type,
                Set = request.Set,
                Rarity = request.Rarity
            };

            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            return card;
        }
        public async Task<bool> DeletarCartaAsync(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null)
                return false;


            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Card?> AtualizarCartaAsync(int id, CardsRequest request)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null)
                return null;
            card.Name = request.Name;
            card.Price = request.Price;
            card.Quantity = request.Quantity;
            card.Type = request.Type;
            card.Set = request.Set;
            card.Rarity = request.Rarity;

            _context.Cards.Update(card);
            await _context.SaveChangesAsync();
            return card;
        }
        public async Task<CardResponse?> GetByIdAsync(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null)
                return null;

            return new CardResponse
            {
                Name = card.Name,
                Price = card.Price,
                Quantity = card.Quantity,
                Type = card.Type,
                Set = card.Set,
                Rarity = card.Rarity
            };
        }
    }

}
