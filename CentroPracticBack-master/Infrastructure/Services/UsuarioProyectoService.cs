using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Infrastructure.Services
{
    public class UsuarioProyectoService : IUsuarioProyectoService
    {
        private readonly IUsuarioProyectoRepository _usuarioProyectoRepository;
        private readonly IUsuarioService _usuarioService;
        private readonly IProyectoService _proyectoService;

        public UsuarioProyectoService(
            IUsuarioProyectoRepository usuarioProyectoRepository,
            IUsuarioService usuarioService,
            IProyectoService proyectoService)
        {
            _usuarioProyectoRepository = usuarioProyectoRepository;
            _usuarioService = usuarioService;
            _proyectoService = proyectoService;
        }

        public async Task AsignarUsuarioAProyectoAsync(UsuarioProyecto usuarioProyecto)
        {
            // Validar existencia de usuario y proyecto
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(usuarioProyecto.UsuarioId);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado.");

            var proyecto = await _proyectoService.ObtenerProyectoPorIdAsync(usuarioProyecto.ProyectoId);
            if (proyecto == null)
                throw new ArgumentException("Proyecto no encontrado.");

            await _usuarioProyectoRepository.AsignarUsuarioAProyectoAsync(usuarioProyecto);
        }

        public async Task<IEnumerable<UsuarioProyecto>> ObtenerUsuariosPorProyectoAsync(Guid proyectoId)
        {
            return await _usuarioProyectoRepository.ObtenerUsuariosPorProyectoAsync(proyectoId);
        }

        public async Task<IEnumerable<UsuarioProyecto>> ObtenerProyectosPorUsuarioAsync(Guid usuarioId)
        {
            return await _usuarioProyectoRepository.ObtenerProyectosPorUsuarioAsync(usuarioId);
        }
        public async Task<UsuarioProyecto> ObtenerPorIdAsync(Guid id)
        {
            return await _usuarioProyectoRepository.ObtenerPorIdAsync(id);
        }
        public async Task EliminarPorIdAsync(Guid id)
        {
            await _usuarioProyectoRepository.EliminarPorIdAsync(id);
        }
        public async Task ActualizarUsuarioProyectoAsync(UsuarioProyecto usuarioProyecto)
        {
            await _usuarioProyectoRepository.ActualizarAsync(usuarioProyecto);
        }
    }
}