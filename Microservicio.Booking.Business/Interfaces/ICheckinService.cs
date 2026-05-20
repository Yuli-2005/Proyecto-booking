using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Checkin;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface ICheckinService
    {
        Task<CheckinResponse> GetByIdAsync(int id);
        Task<IEnumerable<CheckinResponse>> GetAllAsync();
        Task<CheckinResponse> CreateAsync(CrearCheckinRequest request);
        Task UpdateAsync(ActualizarCheckinRequest request);
        Task DeleteAsync(int id);
    }
}
