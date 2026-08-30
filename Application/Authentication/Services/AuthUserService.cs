using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.DTOs.Response;
using PokemonTCGApi.Application.Exceptions.Specific;
using PokemonTCGApi.Application.Helpers;
using PokemonTCGApi.Application.JWT.Services;
using PokemonTCGApi.Application.Models;
using PokemonTCGApi.Infrastructure.Data;

using System.IdentityModel.Tokens.Jwt;
using System.Text;


namespace PokemonTCGApi.Application.Authentication.Services
{
    public class AuthUserService : IAuthUserService
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IJWTService _jwtService;
        private readonly IHelpers _helpers;

        public AuthUserService(
            IConfiguration configuration,
            AppDbContext context, IPasswordHasher<User> passwordHasher, IJWTService jwtService, IHelpers helpers)
        {
            _configuration = configuration;
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _helpers = helpers;
        }


        public async Task<User?> RegistrarAsync(UserRequest request)
        {
            

            User user = new ();


            user.PasswordHash =
                _passwordHasher.HashPassword(user, request.Password);
            //"Pegue a senha enviada e gere um hash para salvar no usuário."
           
            await _helpers.CheckEmailAvailabilityAsync(request.Email);

            user.Email = request.Email;
            user.Name = request.Name;
            user.LastName = request.LastName;
            user.Username = request.Username;
            user.CreatedAt = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<LoginResponse> LoginUser(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            
            if (user == null) {
                throw new UserNotFoundException();
            }
            
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
      
            
            string token =  await _jwtService.GerarTokenAsync(user);

            LoginResponse response = new LoginResponse(token ,user.Name, user.Username, user.Email);

            if (response == null)
            {
                return new LoginResponse(token, user.Name, user.Username, user.Email);
            }


            await _context.SaveChangesAsync();


            if (result == PasswordVerificationResult.Success)
            {
                return response;
            }
            else
            {
                return new LoginResponse(token, user.Name, user.Username, user.Email);
            }

        }

        
    }
}
