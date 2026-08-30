using Microsoft.EntityFrameworkCore;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.Exceptions.Specific;
using PokemonTCGApi.Application.Helpers;
using PokemonTCGApi.Application.Models;
using PokemonTCGApi.Infrastructure.Data;
using System.Data;

namespace PokemonTCGApi.Application.Services.Users
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IHelpers _helpers;

        public UserService(AppDbContext context, IHelpers helpers)
        {
            _context = context;
            _helpers = helpers;
        }

        public async Task<User?> AdicionarUsuarioAsync(UserRequest request)
        {
            string hash =
                        BCrypt.Net.BCrypt.HashPassword(request.Password);


            await _helpers.CheckEmailAvailabilityAsync(request.Email);

            var user = new User
            {
                Name = request.Name,
                LastName = request.LastName,
                Email = request.Email,
                Username = request.Username,
                PasswordHash = hash
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User?> AtualizarUsernameAsync(Guid id, UserRequest request)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                throw new UserNotFoundException("Usuario com esse ID nao encontrado.");

            user.Username = request.Username;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User?> GetById(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }
    }
}
