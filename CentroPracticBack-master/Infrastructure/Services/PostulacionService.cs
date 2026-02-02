using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class PostulacionService : IPostulacionService
    {
        private readonly IPostulacionRepository _postulacionRepository;
        private readonly IUsuarioService _usuarioService;
        private readonly IConvocatoriaService _convocatoriaService;

        public PostulacionService(
            IPostulacionRepository postulacionRepository,
            IUsuarioService usuarioService,
            IConvocatoriaService convocatoriaService)
        {
            _postulacionRepository = postulacionRepository;
            _usuarioService = usuarioService;
            _convocatoriaService = convocatoriaService;
        }

        public async Task CrearPostulacionAsync(Postulacion postulacion)
        {
            // Validación de usuario
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(postulacion.UsuarioId);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado.");

            // Validación de convocatoria si aplica
            if (postulacion.ConvocatoriaId != null)
            {
                var convocatoria = await _convocatoriaService.ObtenerConvocatoriaPorIdAsync(postulacion.ConvocatoriaId.Value);
                if (convocatoria == null)
                    throw new InvalidOperationException("La convocatoria no existe.");
            }

            await _postulacionRepository.AgregarAsync(postulacion);
        }

        public async Task AprobarPostulacionAsync(Guid postulacionId)
        {
            var postulacion = await _postulacionRepository.ObtenerPorIdAsync(postulacionId)
                ?? throw new ArgumentException("Postulación no encontrada.");

            postulacion.Aprobar();
            await _postulacionRepository.ActualizarAsync(postulacion);
        }

        public async Task RechazarPostulacionAsync(Guid postulacionId)
        {
            var postulacion = await _postulacionRepository.ObtenerPorIdAsync(postulacionId)
                ?? throw new ArgumentException("Postulación no encontrada.");

            postulacion.Rechazar();
            await _postulacionRepository.ActualizarAsync(postulacion);
        }

        public async Task ActualizarEstadoAsync(Guid postulacionId, EstadoPostulacion nuevoEstado)
        {
            var postulacion = await _postulacionRepository.ObtenerPorIdAsync(postulacionId)
                ?? throw new ArgumentException("Postulación no encontrada.");

            // Cambia el estado según el valor recibido
            switch (nuevoEstado)
            {
                case EstadoPostulacion.Aprobada:
                    postulacion.Aprobar();
                    break;
                case EstadoPostulacion.Rechazada:
                    postulacion.Rechazar();
                    break;
                case EstadoPostulacion.Pendiente:
                    // Si necesitas lógica para volver a pendiente, agrégala aquí
                    break;
            }

            await _postulacionRepository.ActualizarAsync(postulacion);
        }

        public async Task<IEnumerable<Postulacion>> ObtenerPostulacionesPendientesAsync()
        {
            return await _postulacionRepository.ObtenerPorEstadoAsync(EstadoPostulacion.Pendiente);
        }

        public async Task<Postulacion?> ObtenerPorIdAsync(Guid postulacionId)
        {
            return await _postulacionRepository.ObtenerPorIdAsync(postulacionId);
        }

        public async Task<IEnumerable<Postulacion>> ObtenerPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _postulacionRepository.ObtenerPorUsuarioIdAsync(usuarioId);
        }

        public async Task<IEnumerable<Postulacion>> ObtenerTodasAsync()
        {
            return await _postulacionRepository.ObtenerTodasAsync();
        }

        public async Task EliminarAsync(Guid id)
        {
            await _postulacionRepository.EliminarAsync(id);
        }
    }
}