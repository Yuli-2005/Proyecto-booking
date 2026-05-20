using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Vuelo;
using Microservicio.Booking.Api.Models.Common;

namespace Microservicio.Booking.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class VuelosController : ControllerBase
    {
        private readonly IVueloService _service;

        public VuelosController(IVueloService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(new ApiResponse<System.Collections.Generic.IEnumerable<VueloResponse>>(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(new ApiResponse<VueloResponse>(result));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] CrearVueloRequest request)
        {
            try
            {
                var result = await _service.CreateAsync(request);
                return StatusCode(201, new ApiResponse<VueloResponse>(result, "Vuelo creado exitosamente."));
            }
            catch (Microservicio.Booking.Business.Exceptions.BusinessException ex)
            {
                return BadRequest(new ApiErrorResponse(ex.Message));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "DBA,ADMIN")]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarVueloRequest request)
        {
            request.Id = id;
            await _service.UpdateAsync(request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "DBA,ADMIN")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("{id}/disponibilidad")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDisponibilidad(int id)
        {
            var result = await _service.GetCapacidadDisponibleAsync(id);
            return Ok(new ApiResponse<int>(result));
        }
    }
}
