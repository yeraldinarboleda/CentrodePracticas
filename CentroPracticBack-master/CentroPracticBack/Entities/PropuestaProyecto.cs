using System;

namespace Domain.Entities
{
    public enum EstadoPropuesta
    {
        Pendiente,
        Aprobada,
        Rechazada
    }

    public class PropuestaProyecto
    {
        public Guid Id { get; private set; }
        public Guid UsuarioId { get; private set; }
        public string Titulo { get; private set; }
        public string Descripcion { get; private set; }
        public DateTime FechaEnvio { get; private set; }
        public EstadoPropuesta Estado { get; private set; }
        public Usuario Usuario { get; private set; }
        public PropuestaProyecto(Guid usuarioId, string titulo, string descripcion)
        {
            Id = Guid.NewGuid();
            UsuarioId = usuarioId;
            Titulo = titulo;
            Descripcion = descripcion;
            FechaEnvio = DateTime.UtcNow;
            Estado = EstadoPropuesta.Pendiente;
        }

        public void Aprobar() => Estado = EstadoPropuesta.Aprobada;

        public void Rechazar() => Estado = EstadoPropuesta.Rechazada;
    }
}
