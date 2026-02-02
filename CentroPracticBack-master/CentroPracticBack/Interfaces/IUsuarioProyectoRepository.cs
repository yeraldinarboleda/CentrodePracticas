using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IUsuarioProyectoRepository
    {
        Task AsignarUsuarioAProyectoAsync(UsuarioProyecto relacion);
        Task<IEnumerable<UsuarioProyecto>> ObtenerUsuariosPorProyectoAsync(Guid proyectoId);
        Task<IEnumerable<UsuarioProyecto>> ObtenerProyectosPorUsuarioAsync(Guid usuarioId);
        Task<UsuarioProyecto> ObtenerPorIdAsync(Guid id);
        Task EliminarPorIdAsync(Guid id);
        Task ActualizarAsync(UsuarioProyecto usuarioProyecto);
    }
}