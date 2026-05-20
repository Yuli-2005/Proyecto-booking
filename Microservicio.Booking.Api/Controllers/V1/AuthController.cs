using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Auth;
using Microservicio.Booking.Business.DTOs.Usuario;
using Microservicio.Booking.Api.Models.Common;

namespace Microservicio.Booking.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Register([FromBody] CrearUsuarioRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return StatusCode(201, new ApiResponse<UsuarioResponse>(result, "Usuario registrado exitosamente."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return Ok(new ApiResponse<LoginResponse>(result, "Login exitoso."));
        }
    }
}
