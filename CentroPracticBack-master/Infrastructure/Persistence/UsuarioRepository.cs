using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega un nuevo usuario y guarda cambios.
        /// </summary>
        public async Task AgregarAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza un usuario existente y guarda cambios.
        /// </summary>
        public async Task ActualizarAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene un usuario por Id, incluyendo postulaciones, proyectos postulados y documentos relacionados.
        /// </summary>
        public async Task<Usuario?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Usuarios
                .Include(u => u.Postulaciones)
                .Include(u => u.ProyectosPostulados)
                .Include(u => u.Documentos)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        /// <summary>
        /// Obtiene un usuario por correo electrónico, incluyendo postulaciones, proyectos postulados y documentos relacionados.
        /// </summary>
        public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
        {
            return await _context.Usuarios
                .Include(u => u.Postulaciones)
                .Include(u => u.ProyectosPostulados)
                .Include(u => u.Documentos)
                .FirstOrDefaultAsync(u => u.Correo == correo);
        }

        /// <summary>
        /// Devuelve todos los usuarios, incluyendo postulaciones, proyectos postulados y documentos relacionados.
        /// </summary>
        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Postulaciones)
                .Include(u => u.ProyectosPostulados)
                .Include(u => u.Documentos)
                .ToListAsync();
        }

        /// <summary>
        /// Elimina un usuario por Id y guarda cambios.
        /// </summary>
        public async Task EliminarAsync(Guid id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
        }
        /// <summary>
        /// Busca usuarios por nombre, incluyendo postulaciones, proyectos postulados y documentos relacionados.
        /// </summary>
        public async Task<IEnumerable<Usuario>> BuscarPorNombreAsync(string nombre)
        {
            return await _context.Usuarios
                .Include(u => u.Postulaciones)
                .Include(u => u.ProyectosPostulados)
                .Include(u => u.Documentos)
                .Where(u => u.Nombre.ToLower().Contains(nombre.ToLower()))
                .ToListAsync();
        }
    }
}