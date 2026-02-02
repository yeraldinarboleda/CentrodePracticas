using System;

namespace Application.DTOs
{
    public class ConvocatoriaDto
    {
        public Guid Id { get; set; }
        public Guid ProyectoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool EstaActiva { get; set; }
        public Guid EnviadaPor { get; set; }
        public string NombreAdministrador { get; set; } = string.Empty; 
    }
}

