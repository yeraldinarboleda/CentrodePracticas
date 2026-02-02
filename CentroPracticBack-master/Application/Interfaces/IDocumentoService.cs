using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IDocumentoService
    {
        Task<DocumentoUsuario> SubirDocumentoAsync(DocumentoUsuario documento);
        Task<DocumentoUsuario> ObtenerDocumentoPorIdAsync(Guid documentoId);
        Task<IEnumerable<DocumentoUsuario>> ObtenerDocumentosPorUsuarioAsync(Guid usuarioId);
        Task AprobarDocumentoAsync(Guid documentoId);
        Task RechazarDocumentoAsync(Guid documentoId);
        Task EliminarDocumentoAsync(Guid documentoId);
        Task<IEnumerable<DocumentoUsuario>> ObtenerTodosAsync();

    }
}