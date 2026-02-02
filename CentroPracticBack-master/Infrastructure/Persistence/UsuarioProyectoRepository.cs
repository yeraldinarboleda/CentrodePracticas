using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class UsuarioProyectoRepository : IUsuarioProyectoRepository
    {
        private readonly AppDbContext _context;

        public UsuarioProyectoRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Asigna un usuario a un proyecto y guarda los cambios.
        /// </summary>
        public async Task AsignarUsuarioAProyectoAsync(UsuarioProyecto relacion)
        {
            _context.UsuarioProyectos.Add(relacion);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene todas las relaciones de usuarios asignados a un proyecto específico.
        /// </summary>
        public async Task<IEnumerable<UsuarioProyecto>> ObtenerUsuariosPorProyectoAsync(Guid proyectoId)
        {
            return await _context.UsuarioProyectos
                .Where(up => up.ProyectoId == proyectoId)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene todos los proyectos a los que está asignado un usuario específico.
        /// </summary>
        public async Task<IEnumerable<UsuarioProyecto>> ObtenerProyectosPorUsuarioAsync(Guid usuarioId)
        {
            return await _context.UsuarioProyectos
                .Where(up => up.UsuarioId == usuarioId)
                .ToListAsync();
        }
        public async Task<UsuarioProyecto> ObtenerPorIdAsync(Guid id)
        {
            return await _context.UsuarioProyectos
                .FirstOrDefaultAsync(up => up.Id == id);
        }
        public async Task EliminarPorIdAsync(Guid id)
        {
            var usuarioProyecto = await _context.UsuarioProyectos.FindAsync(id);
            if (usuarioProyecto != null)
            {
                _context.UsuarioProyectos.Remove(usuarioProyecto);
                await _context.SaveChangesAsync();
            }
        }
        public async Task ActualizarAsync(UsuarioProyecto usuarioProyecto)
        {
            _context.UsuarioProyectos.Update(usuarioProyecto);
            await _context.SaveChangesAsync();
        }
    }
}