using System;

namespace Application.DTOs
{
    public class DocumentoUsuarioDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public string NombreArchivo { get; set; }
        public string TipoDocumento { get; set; }
        public string UrlArchivo { get; set; }
        public DateTime FechaSubida { get; set; }
        public string EstadoAprobacion { get; set; }
    }
}