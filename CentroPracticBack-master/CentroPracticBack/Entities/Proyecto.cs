using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public enum EstadoProyecto
    {
        Activo,
        Inactivo
    }

    public class Proyecto
    {
        public Guid Id { get; private set; }
        public string Titulo { get; private set; }
        public string Descripcion { get; private set; }
        public EstadoProyecto Estado { get; private set; }
        public Guid CreadoPorId { get; private set; }
        public DateTime FechaCreacion { get; private set; }
        public Usuario CreadoPor { get; private set; }
        public DateTime? AprobadoEn { get; private set; }
        public Guid? AprobadoPorId { get; private set; }
        public Usuario AprobadoPor { get; private set; }
        public List<Convocatoria> Convocatorias { get; private set; } = new();
        public List<UsuarioProyecto> UsuariosAsignados { get; private set; } = new();
        protected Proyecto() { }

        public Proyecto(Guid creadoPorId, string titulo, string descripcion)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título del proyecto no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción del proyecto no puede estar vacía.");

            if (creadoPorId == Guid.Empty)
                throw new ArgumentException("Usuario creador inválido.");

            Id = Guid.NewGuid();
            CreadoPorId = creadoPorId;
            Titulo = titulo;
            Descripcion = descripcion;
            Estado = EstadoProyecto.Activo;
            FechaCreacion = DateTime.UtcNow;
        }

        public void CambiarEstado(EstadoProyecto nuevoEstado)
        {
            Estado = nuevoEstado;
        }

        public void AsignarUsuario(UsuarioProyecto usuarioProyecto)
        {
            if (usuarioProyecto == null)
                throw new ArgumentNullException(nameof(usuarioProyecto));

            UsuariosAsignados.Add(usuarioProyecto);
        }

        public void AgregarConvocatoria(Convocatoria convocatoria)
        {
            if (convocatoria == null)
                throw new ArgumentNullException(nameof(convocatoria));

            Convocatorias.Add(convocatoria);
        }
        public void Aprobar(Guid usuarioAprobadorId)
        {
            if (usuarioAprobadorId == Guid.Empty)
                throw new ArgumentException("Usuario aprobador inválido.");

            AprobadoEn = DateTime.UtcNow;
            AprobadoPorId = usuarioAprobadorId;
            Estado = EstadoProyecto.Activo; // O el estado que corresponda
        }
        public void SetTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título no puede estar vacío.");
            Titulo = titulo;
        }
        public void SetDescripcion(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción no puede estar vacía.");
            Descripcion = descripcion;
        }
    }
}
