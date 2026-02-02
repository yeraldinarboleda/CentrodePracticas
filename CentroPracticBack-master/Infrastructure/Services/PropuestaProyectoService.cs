using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class PropuestaProyectoService : IPropuestaProyectoService
    {
        private readonly IPropuestaProyectoRepository _propuestaProyectoRepository;
        private readonly IUsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public PropuestaProyectoService(
            IPropuestaProyectoRepository propuestaProyectoRepository,
            IUsuarioService usuarioService,
            IMapper mapper)
        {
            _propuestaProyectoRepository = propuestaProyectoRepository;
            _usuarioService = usuarioService;
            _mapper = mapper;
        }

        public async Task<PropuestaProyecto> CrearPropuestaProyectoAsync(PropuestaProyecto propuestaProyecto)
        {
            // Validar usuario
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(propuestaProyecto.UsuarioId);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado.");

            // Crear la propuesta
            var propuesta = new PropuestaProyecto(
                propuestaProyecto.UsuarioId,
                propuestaProyecto.Titulo,
                propuestaProyecto.Descripcion
            );

            await _propuestaProyectoRepository.AgregarAsync(propuesta);

            // Usar AutoMapper para mapear la propuesta a Proyecto
            return _mapper.Map<PropuestaProyecto>(propuesta);
        }

        public async Task<PropuestaProyecto> ObtenerPropuestaPorIdAsync(Guid propuestaId)
        {
            var propuesta = await _propuestaProyectoRepository.ObtenerPorIdAsync(propuestaId)
                ?? throw new ArgumentException("Propuesta no encontrada.");

            return _mapper.Map<PropuestaProyecto>(propuesta);
        }

        public async Task<IEnumerable<PropuestaProyecto>> ObtenerPropuestasAsync()
        {
            var propuestas = await _propuestaProyectoRepository.ObtenerTodasAsync();
            var lista = new List<PropuestaProyecto>();
            foreach (var propuesta in propuestas)
            {
                lista.Add(_mapper.Map<PropuestaProyecto>(propuesta));
            }
            return lista;
        }

        public async Task AprobarPropuestaAsync(Guid propuestaId)
        {
            var propuesta = await _propuestaProyectoRepository.ObtenerPorIdAsync(propuestaId)
                ?? throw new ArgumentException("Propuesta no encontrada.");

            propuesta.Aprobar();
            await _propuestaProyectoRepository.ActualizarAsync(propuesta);
        }

        public async Task RechazarPropuestaAsync(Guid propuestaId)
        {
            var propuesta = await _propuestaProyectoRepository.ObtenerPorIdAsync(propuestaId)
                ?? throw new ArgumentException("Propuesta no encontrada.");

            propuesta.Rechazar();
            await _propuestaProyectoRepository.ActualizarAsync(propuesta);
        }

        public async Task EliminarPropuestaAsync(Guid propuestaId)
        {
            await _propuestaProyectoRepository.EliminarAsync(propuestaId);
        }

        public async Task<IEnumerable<PropuestaProyecto>> ObtenerPorUsuarioIdAsync(Guid usuarioId)
        {
            var propuestas = await _propuestaProyectoRepository.ObtenerPorUsuarioIdAsync(usuarioId);
            var lista = new List<PropuestaProyecto>();
            foreach (var propuesta in propuestas)
            {
                lista.Add(_mapper.Map<PropuestaProyecto>(propuesta));
            }
            return lista;
        }

    }
}