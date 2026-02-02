using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUsuarioProyectoService
    {
        Task AsignarUsuarioAProyectoAsync(UsuarioProyecto usuarioProyecto);
        Task<IEnumerable<UsuarioProyecto>> ObtenerUsuariosPorProyectoAsync(Guid proyectoId);
        Task<IEnumerable<UsuarioProyecto>> ObtenerProyectosPorUsuarioAsync(Guid usuarioId);
        Task<UsuarioProyecto> ObtenerPorIdAsync(Guid id);
        Task EliminarPorIdAsync(Guid id);
        Task ActualizarUsuarioProyectoAsync(UsuarioProyecto usuarioProyecto);
    }
}