using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ActualizarEstadoPostulacionDto
    {
        public Guid PostulacionId { get; set; }
        public string NuevoEstado { get; set; }
    }
}
