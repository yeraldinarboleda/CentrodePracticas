using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public enum EstadoConvocatoria
    {
        Abierta,
        Cerrada
    }

    public class Convocatoria
    {
        public Guid Id { get; set; }
        public Guid ProyectoId { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoConvocatoria Estado { get; set; }
        public Guid EnviadaPor { get; private set; }
        public Usuario Usuario { get; private set; }
        // Navegación
        public Proyecto Proyecto { get; set; }
        public List<Postulacion> Postulaciones { get; set; } = new();

        protected Convocatoria() { }

        public Convocatoria(Guid proyectoId,  string descripcion, DateTime fechaInicio, DateTime fechaFin)
        {
            if (proyectoId == Guid.Empty)
                throw new ArgumentException("Proyecto inválido.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción no puede estar vacía.");

            if (fechaFin <= fechaInicio)
                throw new ArgumentException("La fecha de fin debe ser posterior a la fecha de inicio.");

            Id = Guid.NewGuid();
            ProyectoId = proyectoId;
            Descripcion = descripcion;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            Estado = EstadoConvocatoria.Abierta;
        }

        public void Cerrar()
        {
            if (Estado == EstadoConvocatoria.Cerrada)
                throw new InvalidOperationException("La convocatoria ya está cerrada.");

            Estado = EstadoConvocatoria.Cerrada;
        }

        public void Reabrir()
        {
            if (Estado == EstadoConvocatoria.Abierta)
                throw new InvalidOperationException("La convocatoria ya está abierta.");

            Estado = EstadoConvocatoria.Abierta;
        }

        public bool EstaActiva()
        {
            var ahora = DateTime.UtcNow;
            return Estado == EstadoConvocatoria.Abierta && ahora >= FechaInicio && ahora <= FechaFin;
        }

        public void AgregarPostulacion(Postulacion postulacion)
        {
            if (postulacion == null)
                throw new ArgumentNullException(nameof(postulacion));

            Postulaciones.Add(postulacion);
        }
        
            public void Actualizar(string descripcion, DateTime fechaInicio, DateTime fechaFin)
        {
            Descripcion = descripcion;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
        }
    }
}
