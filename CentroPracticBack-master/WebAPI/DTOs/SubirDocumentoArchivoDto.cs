using Microsoft.AspNetCore.Http;
using System;

namespace WebAPI.DTOs
{
    public class SubirDocumentoArchivoDto
    {
        public Guid UsuarioId { get; set; }
        public string TipoDocumento { get; set; }
        public IFormFile Archivo { get; set; }
    }
}
