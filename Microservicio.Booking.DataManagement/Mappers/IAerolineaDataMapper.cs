using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IAerolineaDataMapper
    {
        AerolineaModel ToModel(AerolineaEntity entity);
        AerolineaEntity ToEntity(AerolineaModel model);
    }
}