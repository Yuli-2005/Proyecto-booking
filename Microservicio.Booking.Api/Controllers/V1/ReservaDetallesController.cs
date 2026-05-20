using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.ReservaDetalle;
using Microservicio.Booking.Api.Models.Common;

namespace Microservicio.Booking.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class ReservaDetallesController : ControllerBase
    {
        private readonly IReservaDetalleService _service;

        public ReservaDetallesController(IReservaDetalleService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(new ApiResponse<System.Collections.Generic.IEnumerable<ReservaDetalleResponse>>(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(new ApiResponse<ReservaDetalleResponse>(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CrearReservaDetalleRequest request)
        {
            var result = await _service.CreateAsync(request);
            return StatusCode(201, new ApiResponse<ReservaDetalleResponse>(result, "ReservaDetalle creado exitosamente."));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarReservaDetalleRequest request)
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
