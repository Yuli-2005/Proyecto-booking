using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Aeropuerto;
using Microservicio.Booking.Api.Models.Common;

namespace Microservicio.Booking.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class AeropuertosController : ControllerBase
    {
        private readonly IAeropuertoService _service;

        public AeropuertosController(IAeropuertoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(new ApiResponse<System.Collections.Generic.IEnumerable<AeropuertoResponse>>(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(new ApiResponse<AeropuertoResponse>(result));
        }

        [HttpPost]
        [Authorize(Roles = "DBA,ADMIN")]
        public async Task<IActionResult> Create([FromBody] CrearAeropuertoRequest request)
        {
            var result = await _service.CreateAsync(request);
            return StatusCode(201, new ApiResponse<AeropuertoResponse>(result, "Aeropuerto creado exitosamente."));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "DBA,ADMIN")]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarAeropuertoRequest request)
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
    }
}
