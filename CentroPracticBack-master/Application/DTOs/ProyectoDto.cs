using System;

namespace Application.DTOs
{
    public class ProyectoDto
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        public Guid CreadoPorId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? AprobadoEn { get; set; }
        public Guid? AprobadoPorId { get; set; }
    }
}
