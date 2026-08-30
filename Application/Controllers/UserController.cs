using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.DTOs.Response;
using PokemonTCGApi.Application.Exceptions.Specific;
using PokemonTCGApi.Application.Models;
using PokemonTCGApi.Application.Services.Users;

namespace PokemonTCGApi.Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
    
        
        public UserController(IUserService userService, IPasswordHasher<User> passwordHasher)
        {
            _userService = userService;
            
        }

        [HttpPost]
        public async Task<IActionResult> Post(UserRequest request)
        {
          

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userService.AdicionarUsuarioAsync(request);

            if (user == null)
            throw new UserNotFoundException();

            var response = new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                LastName = user.LastName
            };

            return CreatedAtRoute("GetById", new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UserRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userService.AtualizarUsernameAsync(id, request);

            if (user == null)
                throw new UserNotFoundException();

            var response = new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                LastName = user.LastName
            };

            return Ok(response);
        }

        [HttpGet("{id}", Name = "GetById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _userService.GetById(id);


            if (user == null)
                throw new UserNotFoundException("Usuario com esse ID nao encontrado.");

            var response = new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                LastName = user.LastName
            };

            return Ok(response);
        }
    }
}