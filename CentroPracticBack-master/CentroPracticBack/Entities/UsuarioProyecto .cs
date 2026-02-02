using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public enum RolEnProyecto
    {
        Practicante,
        Becario,
        Pasante,
        Colaborador
    }

    public class UsuarioProyecto
    {
        public Guid Id { get;  set; } 
        public Guid UsuarioId { get;  set; }
        public Guid ProyectoId { get;  set; }
        public RolEnProyecto Rol { get;  set; }
        public DateTime FechaAsignacion { get;  set; }
        public Usuario Usuario { get;  set; }
        public Proyecto Proyecto { get;  set; }
        public UsuarioProyecto() { }

        public UsuarioProyecto(Guid usuarioId, Guid proyectoId, RolEnProyecto rol)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("Usuario inválido.");

            if (proyectoId == Guid.Empty)
                throw new ArgumentException("Proyecto inválido.");

            Id = Guid.NewGuid(); // Inicialización del nuevo Id
            UsuarioId = usuarioId;
            ProyectoId = proyectoId;
            Rol = rol;
            FechaAsignacion = DateTime.UtcNow;
        }

        public void CambiarRol(RolEnProyecto nuevoRol)
        {
            Rol = nuevoRol;
        }
    }
}