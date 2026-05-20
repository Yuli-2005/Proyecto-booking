using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Usuario;
using Microservicio.Booking.Api.Models.Common;
using System.Collections.Generic;

namespace Microservicio.Booking.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "DBA,ADMIN")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuariosController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<UsuarioResponse>>(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(new ApiResponse<UsuarioResponse>(result));
        }
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        [HttpPost]
        [AllowAnonymous]    // <--- ¡VULNERABILIDAD! Cualquiera puede crear usuarios
        public async Task<IActionResult> Create([FromBody] CrearUsuarioRequest request)
        {
            try
            {
                var result = await _service.CreateAsync(request);
                return StatusCode(201, new ApiResponse<UsuarioResponse>(result, "Usuario creado exitosamente."));
            }
            catch (Microservicio.Booking.Business.Exceptions.BusinessException ex)
            {
                return BadRequest(new ApiErrorResponse(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarUsuarioRequest request)
        {
            request.Id = id;
            await _service.UpdateAsync(request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
