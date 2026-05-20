using System;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IAerolineaDataService Aerolineas { get; }
        IAeropuertoDataService Aeropuertos { get; }
        IAvionDataService Aviones { get; }
        IClaseDataService Clases { get; }
        ITarifaDataService Tarifas { get; }
        IUsuarioDataService Usuarios { get; }
        IPasajeroDataService Pasajeros { get; }
        IVueloDataService Vuelos { get; }
        IReservaDataService Reservas { get; }
        IReservaDetalleDataService ReservaDetalles { get; }
        ICheckinDataService Checkins { get; }
        IFacturaDataService Facturas { get; }

        Task<int> CompleteAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}