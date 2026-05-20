using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class VueloDataMapper : IVueloDataMapper
    {
        public VueloModel ToModel(VueloEntity entity)
        {
            if (entity == null) return null;
            return new VueloModel
            {
                Id = entity.Id,
                NumeroVuelo = entity.NumeroVuelo,
                AerolineaId = entity.AerolineaId,
                AerolineaNombre = entity.Aerolinea?.Nombre,
                OrigenId = entity.OrigenId,
                OrigenCodigo = entity.Origen?.CodigoIata,
                OrigenCiudad = entity.Origen?.Ciudad,
                DestinoId = entity.DestinoId,
                DestinoCodigo = entity.Destino?.CodigoIata,
                DestinoCiudad = entity.Destino?.Ciudad,
                FechaSalida = entity.FechaSalida,
                FechaLlegada = entity.FechaLlegada,
                Duracion = entity.Duracion,
                AvionId = entity.AvionId,
                AvionMatricula = entity.Avion?.Matricula,
                Estado = entity.Estado
            };
        }

        public VueloEntity ToEntity(VueloModel model)
        {
            if (model == null) return null;
            return new VueloEntity
            {
                Id = model.Id,
                NumeroVuelo = model.NumeroVuelo,
                AerolineaId = model.AerolineaId,
                OrigenId = model.OrigenId,
                DestinoId = model.DestinoId,
                FechaSalida = model.FechaSalida,
                FechaLlegada = model.FechaLlegada,
                Duracion = model.Duracion,
                AvionId = model.AvionId,
                Estado = model.Estado
            };
        }
    }
}