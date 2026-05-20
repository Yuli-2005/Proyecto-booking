using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IReservaDetalleDataMapper
    {
        ReservaDetalleModel ToModel(ReservaDetalleEntity entity);
        ReservaDetalleEntity ToEntity(ReservaDetalleModel model);
    }
}