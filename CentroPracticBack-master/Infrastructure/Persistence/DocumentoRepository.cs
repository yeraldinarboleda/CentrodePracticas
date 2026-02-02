using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class DocumentoRepository : IDocumentoUsuarioRepository
    {
        private readonly AppDbContext _context;

        public DocumentoRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega un nuevo documento de usuario y guarda cambios.
        /// </summary>
        public async Task AgregarAsync(DocumentoUsuario documentoUsuario)
        {
            await _context.DocumentacionUsuarios.AddAsync(documentoUsuario);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza un documento de usuario existente y guarda cambios.
        /// </summary>
        public async Task ActualizarAsync(DocumentoUsuario documentoUsuario)
        {
            _context.DocumentacionUsuarios.Update(documentoUsuario);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene un documento de usuario por Id, incluyendo el usuario relacionado.
        /// </summary>
        public async Task<DocumentoUsuario?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.DocumentacionUsuarios
                .Include(d => d.Usuario)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        /// <summary>
        /// Devuelve todos los documentos de un usuario específico, incluyendo el usuario relacionado.
        /// </summary>
        public async Task<IEnumerable<DocumentoUsuario>> ObtenerPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _context.DocumentacionUsuarios
                .Where(d => d.UsuarioId == usuarioId)
                .Include(d => d.Usuario)
                .ToListAsync();
        }

        /// <summary>
        /// Devuelve todos los documentos de usuario, incluyendo el usuario relacionado.
        /// </summary>
        public async Task<IEnumerable<DocumentoUsuario>> ObtenerTodosAsync()
        {
            return await _context.DocumentacionUsuarios
                .Include(d => d.Usuario)
                .ToListAsync();
        }

        /// <summary>
        /// Elimina un documento de usuario por Id y guarda cambios.
        /// </summary>
        public async Task EliminarAsync(Guid id)
        {
            var documento = await _context.DocumentacionUsuarios.FindAsync(id);
            if (documento != null)
            {
                _context.DocumentacionUsuarios.Remove(documento);
                await _context.SaveChangesAsync();
            }
        }

    }
}