using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IProyectoRepository
    {
        Task AgregarAsync(Proyecto proyecto);
        Task ActualizarAsync(Proyecto proyecto);
        Task<Proyecto?> ObtenerPorIdAsync(Guid id);
        Task<IEnumerable<Proyecto>> ObtenerTodosAsync();
        Task<IEnumerable<Proyecto>> ObtenerPorUsuarioIdAsync(Guid usuarioId);
        Task EliminarAsync(Guid id);
        Task AprobarProyectoAsync(Guid proyectoId, Guid usuarioAprobadorId); // Nuevo método para aprobar
    }
}