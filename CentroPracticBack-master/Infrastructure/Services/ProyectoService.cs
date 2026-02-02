using Domain.Entities;
using Domain.Interfaces;
using Application.Interfaces;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class ProyectoService : IProyectoService
    {
        private readonly IProyectoRepository _proyectoRepository;
        private readonly IUsuarioProyectoRepository _usuarioProyectoRepository;
        private readonly IUsuarioService _usuarioService;

        public ProyectoService(
            IProyectoRepository proyectoRepository,
            IUsuarioService usuarioService,
            IUsuarioProyectoRepository usuarioProyectoRepository)
        {
            _proyectoRepository = proyectoRepository;
            _usuarioService = usuarioService;
            _usuarioProyectoRepository = usuarioProyectoRepository;
        }

        public async Task<Proyecto> CrearProyectoAsync(Guid creadoPorId, string titulo, string descripcion)
        {
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(creadoPorId);
            if (usuario == null)
                throw new ArgumentException("Usuario creador no encontrado.");

            var proyecto = new Proyecto(creadoPorId, titulo, descripcion);
            await _proyectoRepository.AgregarAsync(proyecto);
            return proyecto;
        }

        public async Task CambiarEstadoProyectoAsync(Guid proyectoId, EstadoProyecto nuevoEstado)
        {
            var proyecto = await _proyectoRepository.ObtenerPorIdAsync(proyectoId)
                ?? throw new ArgumentException("Proyecto no encontrado.");

            proyecto.CambiarEstado(nuevoEstado);
            await _proyectoRepository.ActualizarAsync(proyecto);
        }

        public async Task<Proyecto> ObtenerProyectoPorIdAsync(Guid proyectoId)
        {
            return await _proyectoRepository.ObtenerPorIdAsync(proyectoId)
                ?? throw new ArgumentException("Proyecto no encontrado.");
        }

        public async Task<IEnumerable<Proyecto>> ObtenerProyectosActivosAsync()
        {
            var todos = await _proyectoRepository.ObtenerTodosAsync();
            return todos != null ?
                System.Linq.Enumerable.Where(todos, p => p.Estado == EstadoProyecto.Activo) :
                new List<Proyecto>();
        }

        public async Task AsignarUsuarioAsync(Guid proyectoId, Guid usuarioId, RolEnProyecto rol)
        {
            var proyecto = await _proyectoRepository.ObtenerPorIdAsync(proyectoId)
                ?? throw new ArgumentException("Proyecto no encontrado.");

            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(usuarioId);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado.");

            var usuarioProyecto = new UsuarioProyecto
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                ProyectoId = proyectoId,
                Rol = rol,
                FechaAsignacion = DateTime.UtcNow
            };

            proyecto.AsignarUsuario(usuarioProyecto);
            await _usuarioProyectoRepository.AsignarUsuarioAProyectoAsync(usuarioProyecto);
        }

        public async Task<IEnumerable<UsuarioProyecto>> ObtenerUsuariosPorProyectoIdAsync(Guid proyectoId)
        {
            return await _usuarioProyectoRepository.ObtenerUsuariosPorProyectoAsync(proyectoId);
        }

        public async Task<IEnumerable<Proyecto>> ObtenerProyectosPorUsuarioAsync(Guid usuarioId)
        {
            return await _proyectoRepository.ObtenerPorUsuarioIdAsync(usuarioId);
        }

        public async Task ActualizarProyectoAsync(Proyecto proyecto)
        {
            await _proyectoRepository.ActualizarAsync(proyecto);
        }

        public async Task EliminarProyectoAsync(Guid proyectoId)
        {
            await _proyectoRepository.EliminarAsync(proyectoId);
        }

        public async Task AprobarProyectoAsync(Guid proyectoId, Guid usuarioAprobadorId)
        {
            var proyecto = await _proyectoRepository.ObtenerPorIdAsync(proyectoId)
                ?? throw new ArgumentException("Proyecto no encontrado.");

            proyecto.Aprobar(usuarioAprobadorId);
            await _proyectoRepository.AprobarProyectoAsync(proyectoId, usuarioAprobadorId);
        }
        public async Task CrearProyectoCompletoAsync(Proyecto proyecto)
        {
            await _proyectoRepository.AgregarAsync(proyecto);
        }
        public async Task<IEnumerable<Proyecto>> ObtenerProyectosPorEstadoAsync(EstadoProyecto estado)
        {
            var proyectos = await _proyectoRepository.ObtenerTodosAsync();
            return proyectos != null ?
                System.Linq.Enumerable.Where(proyectos, p => p.Estado == estado) :
                new List<Proyecto>();
        }
    }
}