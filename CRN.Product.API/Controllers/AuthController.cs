using Microsoft.AspNetCore.Mvc;
using CRN.Product.Application.Interfaces;
using CRN.Product.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;

namespace CRN.Product.API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Demo user for assessment
            if (request.Username != "admin" || request.Password != "password")
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            var tokens = _tokenService.GenerateTokens(request.Username);

            return Ok(tokens);
        }
    }
}
