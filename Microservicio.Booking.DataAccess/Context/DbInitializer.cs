using Microservicio.Booking.DataAccess.Entities;
using System.Linq;
using System;
using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Context
{
    public static class DbInitializer
    {
        public static void Initialize(BookingDbContext context)
        {
            try
            {
                context.Database.EnsureCreated();

                // 1. USUARIOS (Se guardan en BD. AuthService se encargará de encriptarlas al primer login automáticamente)
                var usuariosSemilla = new List<UsuarioEntity>
                {
                    new UsuarioEntity { Nombre = "Usuario DBA", Email = "dba@booking.com", Password = "Dba@2024", Rol = "DBA", Telefono = "0987654321", Documento = "1712345678", Activo = true, FechaRegistro = DateTime.UtcNow },
                    new UsuarioEntity { Nombre = "Usuario Admin", Email = "admin@booking.com", Password = "Admin@2024", Rol = "ADMIN", Telefono = "0999999999", Documento = "1799999999", Activo = true, FechaRegistro = DateTime.UtcNow },
                    new UsuarioEntity { Nombre = "Usuario Vendedor", Email = "vendedor@booking.com", Password = "Vendedor@2024", Rol = "VENDEDOR", Telefono = "0888888888", Documento = "1788888888", Activo = true, FechaRegistro = DateTime.UtcNow },
                    new UsuarioEntity { Nombre = "Usuario Cliente", Email = "cliente@gmail.com", Password = "Cliente@2024", Rol = "CLIENTE", Telefono = "0777777777", Documento = "1777777777", Activo = true, FechaRegistro = DateTime.UtcNow }
                };

                foreach (var u in usuariosSemilla)
                {
                    var existente = context.Usuarios.FirstOrDefault(x => x.Email == u.Email);
                    if (existente == null)
                    {
                        context.Usuarios.Add(u);
                    }
                    else
                    {
                        // Forzamos la actualización a la nueva clave segura
                        existente.Password = u.Password;
                        existente.Nombre = u.Nombre;
                        existente.Rol = u.Rol;
                    }
                }
                context.SaveChanges();

                // 2. AEROLINEAS
                if (!context.Aerolineas.Any())
                {
                    context.Aerolineas.AddRange(new List<AerolineaEntity> {
                        new AerolineaEntity { Nombre = "Skyway Air", CodigoIata = "SKW", Pais = "Ecuador" },
                        new AerolineaEntity { Nombre = "AeroGlobal", CodigoIata = "AGL", Pais = "Colombia" }
                    });
                    context.SaveChanges();
                }

                // 3. AEROPUERTOS
                if (!context.Aeropuertos.Any())
                {
                    context.Aeropuertos.AddRange(new List<AeropuertoEntity> {
                        new AeropuertoEntity { Nombre = "Mariscal Sucre", CodigoIata = "UIO", Ciudad = "Quito", Pais = "Ecuador" },
                        new AeropuertoEntity { Nombre = "José Joaquín de Olmedo", CodigoIata = "GYE", Ciudad = "Guayaquil", Pais = "Ecuador" }
                    });
                    context.SaveChanges();
                }

                // 4. AVIONES
                if (!context.Aviones.Any())
                {
                    var aeroId = context.Aerolineas.First().Id;
                    context.Aviones.Add(new AvionEntity { Matricula = "HC-ABC", Modelo = "Airbus A320", CapacidadTotal = 180, AerolineaId = aeroId });
                    context.SaveChanges();
                }

                // 5. CLASES Y TARIFAS
                if (!context.Clases.Any())
                {
                    context.Clases.AddRange(new List<ClaseEntity> {
                        new ClaseEntity { Nombre = "Económica", FactorPrecio = 1.0m },
                        new ClaseEntity { Nombre = "Ejecutiva", FactorPrecio = 1.5m }
                    });
                }
                if (!context.Tarifas.Any())
                {
                    context.Tarifas.AddRange(new List<TarifaEntity> {
                        new TarifaEntity { Nombre = "Light", PermiteCambio = false, EquipajeMano = true, EquipajeBodegaKgs = 0, PorcentajeReembolso = 0 },
                        new TarifaEntity { Nombre = "Plus", PermiteCambio = true, EquipajeMano = true, EquipajeBodegaKgs = 23, PorcentajeReembolso = 50 }
                    });
                }
                context.SaveChanges();

                // 6. VUELOS
                if (!context.Vuelos.Any())
                {
                    var aeroId = context.Aerolineas.First().Id;
                    var avionId = context.Aviones.First().Id;
                    var origenId = context.Aeropuertos.First(a => a.CodigoIata == "UIO").Id;
                    var destinoId = context.Aeropuertos.First(a => a.CodigoIata == "GYE").Id;

                    context.Vuelos.Add(new VueloEntity {
                        NumeroVuelo = "SKW-100",
                        AerolineaId = aeroId,
                        AvionId = avionId,
                        OrigenId = origenId,
                        DestinoId = destinoId,
                        FechaSalida = DateTime.Now.AddDays(1),
                        FechaLlegada = DateTime.Now.AddDays(1).AddHours(1),
                        Duracion = TimeSpan.FromHours(1),
                        Estado = "Programado"
                    });
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"--> SEEDER ERROR: {ex.Message}");
            }
        }
    }
}
