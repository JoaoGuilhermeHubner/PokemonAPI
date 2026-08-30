using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using PokemonTCGApi.Application.Models;
using PokemonTCGApi.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace PokemonTCGApi.Application.JWT.Services
{
    public class JWTService : IJWTService
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;


        public JWTService(
            IConfiguration configuration,
            AppDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _configuration = configuration;
            _context = context;
            _passwordHasher = passwordHasher;
        }



        public async Task<string>  GerarTokenAsync(User user)
        {
            try
            {
                var claims = new[]
             {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Username),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),//Claim só aceita texto por isso convertemos o Guid para string
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.GivenName, user.Name),
            };
                var jwtSection =
                _configuration.GetRequiredSection("Jwt");


                var key = new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(jwtSection["Key"]!));

                var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);


                var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials //"Use essa chave secreta e esse algoritmo para assinar o token." e essa assinatura garante que ninguém altere o conteúdo do JWT.
                );

                return new JwtSecurityTokenHandler().WriteToken(token);


            }
            catch (Exception e)
            {
                // Tratamento de erro robusto
                throw new Exception("Erro ao gerar token JWT: " + e.Message, e);

            }

        }
    }
}