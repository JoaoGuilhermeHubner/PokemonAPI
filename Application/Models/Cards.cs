using System;
using System.ComponentModel.DataAnnotations;

namespace PokemonTCGApi.Application.Models
{
    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        DoubleRare,
        UltraRare
        
    }

    public class Card
    {
        [Key]
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        public string Set { get; set; } = string.Empty;
        public Rarity Rarity { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; } = string.Empty;
        public Guid? CollectionId { get; set; }
        public Collection? Collection { get; set; }

    }
}//modelo de dados para a carta, com as propriedades e o atributo de chave primária para o Id

