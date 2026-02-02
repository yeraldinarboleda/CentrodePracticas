using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IPropuestaProyectoService
    {
        Task<PropuestaProyecto> CrearPropuestaProyectoAsync(PropuestaProyecto propuestaProyecto);
        Task<PropuestaProyecto> ObtenerPropuestaPorIdAsync(Guid propuestaId);
        Task<IEnumerable<PropuestaProyecto>> ObtenerPropuestasAsync();
        Task AprobarPropuestaAsync(Guid propuestaId);
        Task RechazarPropuestaAsync(Guid propuestaId);
        Task EliminarPropuestaAsync(Guid propuestaId);
        Task<IEnumerable<PropuestaProyecto>> ObtenerPorUsuarioIdAsync(Guid usuarioId);
    }
}
