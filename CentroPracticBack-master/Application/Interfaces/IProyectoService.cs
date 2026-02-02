using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IProyectoService
{
    Task<Proyecto> CrearProyectoAsync(Guid creadoPorId, string titulo, string descripcion);
    Task CambiarEstadoProyectoAsync(Guid proyectoId, EstadoProyecto nuevoEstado);
    Task<Proyecto> ObtenerProyectoPorIdAsync(Guid proyectoId);
    Task<IEnumerable<Proyecto>> ObtenerProyectosActivosAsync();
    Task AsignarUsuarioAsync(Guid proyectoId, Guid usuarioId, RolEnProyecto rol);
    Task<IEnumerable<UsuarioProyecto>> ObtenerUsuariosPorProyectoIdAsync(Guid proyectoId);
    Task<IEnumerable<Proyecto>> ObtenerProyectosPorUsuarioAsync(Guid usuarioId);
    Task ActualizarProyectoAsync(Proyecto proyecto);
    Task EliminarProyectoAsync(Guid proyectoId);
    Task AprobarProyectoAsync(Guid proyectoId, Guid usuarioAprobadorId);
    Task<IEnumerable<Proyecto>> ObtenerProyectosPorEstadoAsync(EstadoProyecto estado);
    Task CrearProyectoCompletoAsync(Proyecto proyecto);
}