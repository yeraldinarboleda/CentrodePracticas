using System;

namespace Application.DTOs
{
    public class UsuarioDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }
        public string LugarProcedencia { get; set; }
        public string LugarResidencia { get; set; }
        public string InstitucionEducativa { get; set; }
        public DateTime Creado { get; set; }
    }
}