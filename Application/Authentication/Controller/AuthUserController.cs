
using Microsoft.AspNetCore.Mvc;
using PokemonTCGApi.Application.Authentication.Services;
using PokemonTCGApi.Application.DTOs.Request;
using PokemonTCGApi.Application.Models;

namespace PokemonTCGApi.Application.Authentication.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthUserController : ControllerBase
    {
        private readonly IAuthUserService _AuthUserService;

        public AuthUserController(IAuthUserService AuthUserService)
        {
            _AuthUserService = AuthUserService;
        }

        [HttpPost("registrar")]
        public async Task<ActionResult<User>> Post(UserRequest request)
        {
           
            var user = await _AuthUserService.RegistrarAsync(request);

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginRequest>> LoginAsync(LoginRequest request)
        {

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Invalid", "Invalid request data.");
            }

            object token = await _AuthUserService.LoginUser(request); // Aqui você pode implementar a geração de um token JWT real.

            return Ok(token);
        }
    }

}
