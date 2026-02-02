using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DocumentoService : IDocumentoService
    {
        private readonly IDocumentoUsuarioRepository _documentoUsuarioRepository;

        public DocumentoService(IDocumentoUsuarioRepository documentoUsuarioRepository)
        {
            _documentoUsuarioRepository = documentoUsuarioRepository;
        }

        public async Task<DocumentoUsuario> SubirDocumentoAsync(DocumentoUsuario documento)
        {
            await _documentoUsuarioRepository.AgregarAsync(documento);
            return documento;
        }

        public async Task<DocumentoUsuario> ObtenerDocumentoPorIdAsync(Guid documentoId)
        {
            var documento = await _documentoUsuarioRepository.ObtenerPorIdAsync(documentoId);
            if (documento == null)
                throw new ArgumentException("Documento no encontrado.");
            return documento;
        }

        public async Task<IEnumerable<DocumentoUsuario>> ObtenerDocumentosPorUsuarioAsync(Guid usuarioId)
        {
            return await _documentoUsuarioRepository.ObtenerPorUsuarioIdAsync(usuarioId);
        }

        public async Task AprobarDocumentoAsync(Guid documentoId)
        {
            var documento = await _documentoUsuarioRepository.ObtenerPorIdAsync(documentoId)
                ?? throw new ArgumentException("Documento no encontrado.");
            documento.Aprobar();
            await _documentoUsuarioRepository.ActualizarAsync(documento);
        }

        public async Task RechazarDocumentoAsync(Guid documentoId)
        {
            var documento = await _documentoUsuarioRepository.ObtenerPorIdAsync(documentoId)
                ?? throw new ArgumentException("Documento no encontrado.");
            documento.Rechazar();
            await _documentoUsuarioRepository.ActualizarAsync(documento);
        }

        public async Task EliminarDocumentoAsync(Guid documentoId)
        {
            await _documentoUsuarioRepository.EliminarAsync(documentoId);
        }

        public async Task<IEnumerable<DocumentoUsuario>> ObtenerTodosAsync()
        {
            return await _documentoUsuarioRepository.ObtenerTodosAsync();
        }

    }
}