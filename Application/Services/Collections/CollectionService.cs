using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using PokemonTCGApi.Application.Common;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.DTOs.Response;
using PokemonTCGApi.Application.Models;
using PokemonTCGApi.Infrastructure.Data;

using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PokemonTCGApi.Application.Services.Collections
{
    public class CollectionService : ICollectionService
    {
        private readonly AppDbContext _context;

        public CollectionService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Collection> CriarCollectionAsync(Guid userId)
        {
            var collection = new Collection
            {
                UserId = userId
            };

            _context.Collections.Add(collection);
            await _context.SaveChangesAsync();

            return collection;
            //Controller chama →
            //Service cria objeto →
            //EF salva no banco →
            //Retorna coleção criada
        }
        public async Task AddCartaAsync(AddCartaRequest request)
        {
            var existing = await _context.CollectionCards
                .FirstOrDefaultAsync(x =>
                    x.CollectionId == request.CollectionId &&
                    x.CardId == request.CardId);

            if (existing != null)
            {
                existing.Quantity += request.Quantity;
            }
            else
            {
                var newItem = new CollectionCard
                {
                    CollectionId = request.CollectionId,
                    CardId = request.CardId,
                    Quantity = request.Quantity
                };

                _context.CollectionCards.Add(newItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<PaginacaoResultado<CollectionResponse>> BuscarColeçõesAsync(Guid userId, int page, int pageSize)

        {
            if (page <= 0)
                page = 1;

            if (pageSize <= 0)
                pageSize = 10;

            var query = _context.Collections

              .Include(c => c.User)
              .Where(c => c.UserId == userId)
                // carrega a relação Collection -> CollectionCards
                .Include(c => c.CollectionCards)
                // carrega a relação CollectionCards -> Card
                .ThenInclude(cc => cc.Card)

                .AsQueryable();

            int totalColecoes = await query.CountAsync();

            var colecoes = await query
                
                .OrderBy(c => c.Id)

                .Skip((page - 1) * pageSize)

                .Take(pageSize)

                .ToListAsync();

            var response = colecoes.Select(c => new CollectionResponse
            {
                Id = c.Id,//Id da Collection
                UserId = c.UserId,//Id do User dono da Collection
                Cards = c.CollectionCards.Select(cc => new CardResponse
                {
                    Name = cc.Card.Name,
                    Quantity = cc.Quantity
                }).ToList()
            }).ToList();

            return new PaginacaoResultado<CollectionResponse>
            {
                Itens = response,
                TotalRegistros = totalColecoes,
                page = page,
                pageSize = pageSize
            };
        }

        public async Task<CollectionResponse?> GetByIdAsync(int id)
        {
            var collection = await _context.Collections.FindAsync(id);
            if (collection == null)
                return null;

            return new CollectionResponse
            {
                Id = collection.Id,
                UserId = collection.UserId,
                Cards = collection.CollectionCards.Select(cc => new CardResponse
                {
                    Name = cc.Card.Name,
                    Set = cc.Card.Set,
                    Rarity = cc.Card.Rarity,
                    Price = cc.Card.Price,
                    Quantity = cc.Card.Quantity,
                    Type = cc.Card.Type
                }).ToList()
            };
        }
        public async Task<bool> DeletarCollectionAsync(int id)
        {
            var collection = await _context.Collections.FindAsync(id);
            if (collection == null)
                return false;


            _context.Collections.Remove(collection);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task DeleteCartaAsync(AddCartaRequest request)
        {
            var existing = await _context.CollectionCards
                .FirstOrDefaultAsync(x =>
                    x.CollectionId == request.CollectionId &&
                    x.CardId == request.CardId);

            if (existing != null)
            {
                existing.Quantity -= request.Quantity;
                if (existing.Quantity <= 0)
                {
                    _context.CollectionCards.Remove(existing);
                }
                
                
            }
            await _context.SaveChangesAsync();
        }

    }
    
}