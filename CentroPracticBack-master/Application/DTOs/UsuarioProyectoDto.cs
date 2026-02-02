using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UsuarioProyectoDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Guid ProyectoId { get; set; }
        public string Rol { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public string NombreUsuario { get; set; }      
        public string NombreProyecto { get; set; }     
    }
}
