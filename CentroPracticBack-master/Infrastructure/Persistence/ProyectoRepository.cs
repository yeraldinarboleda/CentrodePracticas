using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class ProyectoRepository : IProyectoRepository
    {
        private readonly AppDbContext _context;

        public ProyectoRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega un nuevo proyecto y guarda cambios.
        /// </summary>
        public async Task AgregarAsync(Proyecto proyecto)
        {
            await _context.Proyectos.AddAsync(proyecto);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza un proyecto existente y guarda cambios.
        /// </summary>
        public async Task ActualizarAsync(Proyecto proyecto)
        {
            _context.Proyectos.Update(proyecto);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene un proyecto por Id, incluyendo el usuario creador, convocatorias y usuarios asignados.
        /// </summary>
        public async Task<Proyecto?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Proyectos
                .Include(p => p.CreadoPor)
                .Include(p => p.Convocatorias)
                .Include(p => p.UsuariosAsignados)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Devuelve todos los proyectos, incluyendo el usuario creador, convocatorias y usuarios asignados.
        /// </summary>
        public async Task<IEnumerable<Proyecto>> ObtenerTodosAsync()
        {
            return await _context.Proyectos
                .Include(p => p.CreadoPor)
                .Include(p => p.Convocatorias)
                .Include(p => p.UsuariosAsignados)
                .ToListAsync();
        }

        /// <summary>
        /// Devuelve todos los proyectos en los que participa un usuario específico.
        /// </summary>
        public async Task<IEnumerable<Proyecto>> ObtenerPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _context.Proyectos
                .Include(p => p.CreadoPor)
                .Include(p => p.Convocatorias)
                .Include(p => p.UsuariosAsignados)
                .Where(p => p.UsuariosAsignados.Any(up => up.UsuarioId == usuarioId))
                .ToListAsync();
        }

        /// <summary>
        /// Elimina un proyecto por Id y guarda cambios.
        /// </summary>
        public async Task EliminarAsync(Guid id)
        {
            var proyecto = await _context.Proyectos.FindAsync(id);
            if (proyecto != null)
            {
                _context.Proyectos.Remove(proyecto);
                await _context.SaveChangesAsync();
            }
        }
        /// <summary>
        /// Aprueba un proyecto, actualizando su estado y registrando el usuario aprobador.
        /// </summary>
        public async Task AprobarProyectoAsync(Guid proyectoId, Guid usuarioAprobadorId)
        {
            var proyecto = await _context.Proyectos.FindAsync(proyectoId);
            if (proyecto != null)
            {
                proyecto.Aprobar(usuarioAprobadorId);
                _context.Proyectos.Update(proyecto);
                await _context.SaveChangesAsync();
            }
        }
    }
}