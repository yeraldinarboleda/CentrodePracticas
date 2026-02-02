using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPropuestaProyectoRepository
    {
        Task AgregarAsync(PropuestaProyecto propuestaProyecto);
        Task ActualizarAsync(PropuestaProyecto propuestaProyecto);
        Task<PropuestaProyecto?> ObtenerPorIdAsync(Guid id);
        Task<IEnumerable<PropuestaProyecto>> ObtenerTodasAsync();
        Task<IEnumerable<PropuestaProyecto>> ObtenerPorUsuarioIdAsync(Guid usuarioId);
        Task EliminarAsync(Guid id);
    }
}