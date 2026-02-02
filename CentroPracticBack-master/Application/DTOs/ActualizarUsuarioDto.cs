using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ActualizarUsuarioDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }
        public string LugarProcedencia { get; set; }
        public string LugarResidencia { get; set; }
        public string InstitucionEducativa { get; set; }
    }
}