using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CrearDocumentoDto
    {
        public Guid UsuarioId { get; set; }
        public string Nombre { get; set; }
        public string TipoDocumento { get; set; }
        public string UrlArchivo { get; set; }
        public DateTime FechaSubida { get; set; }
    }
}
