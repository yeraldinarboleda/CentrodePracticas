using System;
using System.Threading.Tasks;
using Application.Interfaces;

namespace Application.UseCases
{
    public class AprobarDocumentoUseCase
    {
        private readonly IDocumentoService _documentoService;

        public AprobarDocumentoUseCase(IDocumentoService documentoService)
        {
            _documentoService = documentoService;
        }

        public async Task EjecutarAsync(Guid documentoId)
        {
            await _documentoService.AprobarDocumentoAsync(documentoId);
        }
    }
}