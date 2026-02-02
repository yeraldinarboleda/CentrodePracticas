using System;

namespace Application.DTOs
{
    public class PostulacionDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Guid? ConvocatoriaId { get; set; }
        public DateTime FechaPostulacion { get; set; }
        public string Mensaje { get; set; }
        public string Modalidad { get; set; }
        public string Estado { get; set; }
    }
}