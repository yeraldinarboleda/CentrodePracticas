using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{

    public enum Modalidad
    {
        Practicante,
        Becario,
        Pasante
    }
    
    public enum EstadoPostulacion
    {
        Pendiente,
        Aprobada,
        Rechazada
    }

    public class Postulacion
    {
        public Guid Id { get; private set; }
        public Guid UsuarioId { get; private set; }
        public Guid? ConvocatoriaId { get; private set; } 
        public DateTime FechaPostulacion { get; private set; }
        public String Mensaje { get; private set; }
        public Modalidad Modalidad { get; private set; }
        public EstadoPostulacion Estado { get; private set; }
        public Usuario Usuario { get; private set; }
        public Convocatoria? Convocatoria { get; private set; }

        // Constructor protegido para EF
        protected Postulacion() { }

        public Postulacion(
            Guid usuarioId,
            string mensaje,
            Modalidad modalidad,
            Guid? convocatoriaId = null,
            Guid? id = null,
            DateTime? fechaPostulacion = null,
            EstadoPostulacion? estado = null)
        {
            // Validación
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("Usuario inválido.");
            
            if (string.IsNullOrWhiteSpace(mensaje))
                throw new ArgumentException("El mensaje no puede estar vacío.");

            // Asignación de propiedades
            Id = id ?? Guid.NewGuid();
            UsuarioId = usuarioId;
            ConvocatoriaId = convocatoriaId;
            FechaPostulacion = fechaPostulacion ?? DateTime.UtcNow;
            Mensaje = mensaje;
            Modalidad = modalidad;
            Estado = estado ?? EstadoPostulacion.Pendiente;
        }

        public void Aprobar()
        {
            if (Estado != EstadoPostulacion.Pendiente)
                throw new InvalidOperationException("La postulación ya ha sido procesada.");

            Estado = EstadoPostulacion.Aprobada;
        }

        public void Rechazar()
        {
            if (Estado != EstadoPostulacion.Pendiente)
                throw new InvalidOperationException("La postulación ya ha sido procesada.");

            Estado = EstadoPostulacion.Rechazada;
        }
    }
}
