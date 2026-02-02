using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class AsignarUsuarioProyectoDto
    {
        public Guid ProyectoId { get; set; }
        public Guid UsuarioId { get; set; }
        public string Rol { get; set; } 
    }
}
