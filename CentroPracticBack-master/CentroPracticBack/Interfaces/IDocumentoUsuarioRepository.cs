using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IDocumentoUsuarioRepository
    {
        Task AgregarAsync(DocumentoUsuario documentoUsuario);
        Task ActualizarAsync(DocumentoUsuario documentoUsuario);
        Task<DocumentoUsuario?> ObtenerPorIdAsync(Guid id);
        Task<IEnumerable<DocumentoUsuario>> ObtenerPorUsuarioIdAsync(Guid usuarioId);
        Task<IEnumerable<DocumentoUsuario>> ObtenerTodosAsync();
        Task EliminarAsync(Guid id);

    }
}