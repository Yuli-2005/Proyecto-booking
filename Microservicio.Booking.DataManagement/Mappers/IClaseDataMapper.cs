using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IClaseDataMapper
    {
        ClaseModel ToModel(ClaseEntity entity);
        ClaseEntity ToEntity(ClaseModel model);
    }
}