using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ActualizarDocumentoDto
    {
        public string Nombre { get; set; }
        public string TipoDocumento { get; set; }
        public string UrlArchivo { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public string EstadoAprobacion { get; set; }
    }
}
