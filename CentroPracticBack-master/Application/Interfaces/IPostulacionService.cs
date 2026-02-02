using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IPostulacionService
    {
        Task CrearPostulacionAsync(Postulacion postulacion);
        Task AprobarPostulacionAsync(Guid postulacionId);
        Task RechazarPostulacionAsync(Guid postulacionId);
        Task ActualizarEstadoAsync(Guid postulacionId, EstadoPostulacion nuevoEstado);

        Task<IEnumerable<Postulacion>> ObtenerPostulacionesPendientesAsync();
        Task<Postulacion?> ObtenerPorIdAsync(Guid postulacionId);
        Task<IEnumerable<Postulacion>> ObtenerPorUsuarioIdAsync(Guid usuarioId);
        Task<IEnumerable<Postulacion>> ObtenerTodasAsync();
        Task EliminarAsync(Guid id);
    }
}