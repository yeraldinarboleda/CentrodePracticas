using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class PropuestaProyectoRepository : IPropuestaProyectoRepository
    {
        private readonly AppDbContext _context;

        public PropuestaProyectoRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega una nueva propuesta de proyecto y guarda cambios.
        /// </summary>
        public async Task AgregarAsync(PropuestaProyecto propuestaProyecto)
        {
            await _context.ProyectosPostulados.AddAsync(propuestaProyecto);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza una propuesta de proyecto existente y guarda cambios.
        /// </summary>
        public async Task ActualizarAsync(PropuestaProyecto propuestaProyecto)
        {
            _context.ProyectosPostulados.Update(propuestaProyecto);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene una propuesta de proyecto por Id, incluyendo el usuario relacionado.
        /// </summary>
        public async Task<PropuestaProyecto?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.ProyectosPostulados
                .Include(pp => pp.Usuario)
                .FirstOrDefaultAsync(pp => pp.Id == id);
        }

        /// <summary>
        /// Devuelve todas las propuestas de proyecto, incluyendo el usuario relacionado.
        /// </summary>
        public async Task<IEnumerable<PropuestaProyecto>> ObtenerTodasAsync()
        {
            return await _context.ProyectosPostulados
                .Include(pp => pp.Usuario)
                .ToListAsync();
        }

        /// <summary>
        /// Devuelve todas las propuestas de proyecto asociadas a un usuario específico.
        /// </summary>
        public async Task<IEnumerable<PropuestaProyecto>> ObtenerPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _context.ProyectosPostulados
                .Where(pp => pp.UsuarioId == usuarioId)
                .Include(pp => pp.Usuario)
                .ToListAsync();
        }

        /// <summary>
        /// Elimina una propuesta de proyecto por Id y guarda cambios.
        /// </summary>
        public async Task EliminarAsync(Guid id)
        {
            var propuesta = await _context.ProyectosPostulados.FindAsync(id);
            if (propuesta != null)
            {
                _context.ProyectosPostulados.Remove(propuesta);
                await _context.SaveChangesAsync();
            }
        }

    }
}