using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class ConvocatoriaRepository : IConvocatoriaRepository
    {
        private readonly AppDbContext _context;

        public ConvocatoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega una nueva convocatoria y guarda cambios.
        /// </summary>
        public async Task AgregarAsync(Convocatoria convocatoria)
        {
            await _context.Convocatorias.AddAsync(convocatoria);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza una convocatoria existente y guarda cambios.
        /// </summary>
        public async Task ActualizarAsync(Convocatoria convocatoria)
        {
            _context.Convocatorias.Update(convocatoria);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene una convocatoria por Id, incluyendo Proyecto, Usuario y Postulaciones relacionadas.
        /// </summary>
        public async Task<Convocatoria?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Convocatorias
                .Include(c => c.Proyecto)
                .Include(c => c.Usuario)
                .Include(c => c.Postulaciones)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        /// <summary>
        /// Devuelve todas las convocatorias, incluyendo Proyecto, Usuario y Postulaciones relacionadas.
        /// </summary>
        public async Task<IEnumerable<Convocatoria>> ObtenerTodasAsync()
        {
            return await _context.Convocatorias
                .Include(c => c.Proyecto)
                .Include(c => c.Usuario)
                .Include(c => c.Postulaciones)
                .ToListAsync();
        }

        /// <summary>
        /// Devuelve todas las convocatorias asociadas a un proyecto específico.
        /// </summary>
        public async Task<IEnumerable<Convocatoria>> ObtenerPorProyectoIdAsync(Guid proyectoId)
        {
            return await _context.Convocatorias
                .Where(c => c.ProyectoId == proyectoId)
                .Include(c => c.Proyecto)
                .Include(c => c.Usuario)
                .Include(c => c.Postulaciones)
                .ToListAsync();
        }

        /// <summary>
        /// Elimina una convocatoria por Id y guarda cambios.
        /// </summary>
        public async Task EliminarAsync(Guid id)
        {
            var convocatoria = await _context.Convocatorias.FindAsync(id);
            if (convocatoria != null)
            {
                _context.Convocatorias.Remove(convocatoria);
                await _context.SaveChangesAsync();
            }
        }
    }
}