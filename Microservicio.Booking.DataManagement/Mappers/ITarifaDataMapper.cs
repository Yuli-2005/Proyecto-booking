using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface ITarifaDataMapper
    {
        TarifaModel ToModel(TarifaEntity entity);
        TarifaEntity ToEntity(TarifaModel model);
    }
}