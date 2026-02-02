using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CrearPropuestaProyectoDto
    {
        public Guid ConvocatoriaId { get; set; }
        public Guid UsuarioId { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Objetivos { get; set; }
    }
}
