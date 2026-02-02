using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class PostulacionRepository : IPostulacionRepository
    {
        private readonly AppDbContext _context;

        public PostulacionRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega una nueva postulacion a la base de datos.
        /// </summary>

        public async Task AgregarAsync(Postulacion postulacion)
        {
            await _context.Postulaciones.AddAsync(postulacion);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza una postulacion existente en la base de datos.
        /// </summary>
        public async Task ActualizarAsync(Postulacion postulacion)
        {
            _context.Postulaciones.Update(postulacion);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene una postulacion por su ID.
        /// </summary>
        public async Task<Postulacion?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Postulaciones
                                 .Include(p => p.Convocatoria)
                                 .Include(p => p.Usuario)
                                 .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Obtiene todas las postulaciones con un estado específico.
        /// </summary>
        public async Task<IEnumerable<Postulacion>> ObtenerPorEstadoAsync(EstadoPostulacion estado)
        {
            return await _context.Postulaciones
                                 .Where(p => p.Estado == estado)
                                 .AsNoTracking()
                                 .ToListAsync();
        }

        /// <summary>
        /// Obtiene todas las postulaciones de un usuario específico.
        /// </summary>
        public async Task<IEnumerable<Postulacion>> ObtenerPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _context.Postulaciones
                .Where(p => p.UsuarioId == usuarioId)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene todas las postulaciones.
        /// </summary>
        public async Task<IEnumerable<Postulacion>> ObtenerTodasAsync()
        {
            return await _context.Postulaciones
                .Include(p => p.Convocatoria)
                .Include(p => p.Usuario)
                .ToListAsync();
        }

        /// <summary>
        /// Elimina una postulacion por su ID.
        /// </summary>
        public async Task EliminarAsync(Guid id)
        {
            var postulacion = await _context.Postulaciones.FindAsync(id);
            if (postulacion != null)
            {
                _context.Postulaciones.Remove(postulacion);
                await _context.SaveChangesAsync();
            }
        }
    }
}