using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class ConvocatoriaService : IConvocatoriaService
    {
        private readonly IConvocatoriaRepository _convocatoriaRepository;

        public ConvocatoriaService(IConvocatoriaRepository convocatoriaRepository)
        {
            _convocatoriaRepository = convocatoriaRepository;
        }

        public async Task<Convocatoria> CrearConvocatoriaAsync(Guid proyectoId, string descripcion, DateTime fechaInicio, DateTime fechaFin)
        {
            var convocatoria = new Convocatoria(proyectoId, descripcion, fechaInicio, fechaFin);
            await _convocatoriaRepository.AgregarAsync(convocatoria);
            return convocatoria;
        }

        public async Task CerrarConvocatoriaAsync(Guid convocatoriaId)
        {
            var convocatoria = await _convocatoriaRepository.ObtenerPorIdAsync(convocatoriaId)
                ?? throw new ArgumentException("Convocatoria no encontrada.");

            convocatoria.Cerrar();
            await _convocatoriaRepository.ActualizarAsync(convocatoria);
        }

        public async Task ReabrirConvocatoriaAsync(Guid convocatoriaId)
        {
            var convocatoria = await _convocatoriaRepository.ObtenerPorIdAsync(convocatoriaId)
                ?? throw new ArgumentException("Convocatoria no encontrada.");

            convocatoria.Reabrir();
            await _convocatoriaRepository.ActualizarAsync(convocatoria);
        }

        public async Task<bool> EstaActivaAsync(Guid convocatoriaId)
        {
            var convocatoria = await _convocatoriaRepository.ObtenerPorIdAsync(convocatoriaId)
                ?? throw new ArgumentException("Convocatoria no encontrada.");

            return convocatoria.EstaActiva();
        }

        public async Task AgregarPostulacionAsync(Guid convocatoriaId, Postulacion postulacion)
        {
            var convocatoria = await _convocatoriaRepository.ObtenerPorIdAsync(convocatoriaId)
                ?? throw new ArgumentException("Convocatoria no encontrada.");

            convocatoria.AgregarPostulacion(postulacion);
            await _convocatoriaRepository.ActualizarAsync(convocatoria);
        }

        public async Task<Convocatoria> ObtenerConvocatoriaPorIdAsync(Guid convocatoriaId)
        {
            return await _convocatoriaRepository.ObtenerPorIdAsync(convocatoriaId)
                ?? throw new ArgumentException("Convocatoria no encontrada.");
        }

        public async Task<IEnumerable<Convocatoria>> ObtenerConvocatoriasAsync()
        {
            return await _convocatoriaRepository.ObtenerTodasAsync();
        }

        public async Task ActualizarConvocatoriaAsync(Convocatoria convocatoria)
        {
            await _convocatoriaRepository.ActualizarAsync(convocatoria);
        }

        public async Task EliminarConvocatoriaAsync(Guid convocatoriaId)
        {
            var convocatoria = await _convocatoriaRepository.ObtenerPorIdAsync(convocatoriaId)
                ?? throw new ArgumentException("Convocatoria no encontrada.");

            await _convocatoriaRepository.EliminarAsync(convocatoriaId);
        }

    }
}