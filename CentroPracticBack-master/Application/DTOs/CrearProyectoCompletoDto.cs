using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.DTOs
{
    public class CrearProyectoCompletoDto
    {
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public Guid CreadoPorId { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public Guid? AprobadoPorId { get; set; }
        public DateTime? AprobadoEn { get; set; }
        public EstadoProyecto Estado { get; set; }
    }
}
