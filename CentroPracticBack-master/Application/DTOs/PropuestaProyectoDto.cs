using System;

namespace Application.DTOs
{
    public class PropuestaProyectoDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public string NombreUsuario { get; set; } 
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string Estado { get; set; }
    }
}