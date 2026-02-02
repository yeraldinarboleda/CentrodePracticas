using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ActualizarEstadoPropuestaDto
    {
        public Guid Id { get; set; }
        public string Estado { get; set; } // Por ejemplo: Aprobada, Rechazada
    }
}
