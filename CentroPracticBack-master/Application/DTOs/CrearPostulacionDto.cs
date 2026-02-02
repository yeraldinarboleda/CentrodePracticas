using System;

namespace Application.DTOs
{
    public class CrearPostulacionDto
    {
        public Guid UsuarioId { get; set; }
        public Guid? ConvocatoriaId { get; set; }
        public string Mensaje { get; set; }
        public string Modalidad { get; set; }
    }
}
