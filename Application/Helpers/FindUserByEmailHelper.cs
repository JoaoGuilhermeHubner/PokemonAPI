using Microsoft.EntityFrameworkCore;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.Exceptions.Specific;
using PokemonTCGApi.Infrastructure.Data;

namespace PokemonTCGApi.Application.Helpers
{
    public class CheckEmailAvailability : IHelpers
    {
        private readonly AppDbContext _context;

        public CheckEmailAvailability(AppDbContext context)
        {
            _context = context;
        }

        public async Task CheckEmailAvailabilityAsync(string email)
        {
            var UserExisting = await _context.Users
               .FirstOrDefaultAsync(x => x.Email == email);

            if (UserExisting != null)
            {
                throw new UserAlreadyExistsException();
            }

            return ;
        }

       
    }
}

