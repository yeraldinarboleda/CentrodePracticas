using System;
using System.Collections.Generic;
using BCrypt.Net;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public enum RolUsuario
    {
        estudiante,
        practicante,
        tutor,
        administrador,
        becario,
        pasante
    }

    public class Usuario
    {
        [Column("id_usuario")]
        public Guid Id { get; private set; } 
        public string Nombre { get; private set; }
        public string Correo { get; private set; }
        public RolUsuario Rol { get; private set; }
        public string ContraseñaHash { get; private set; }
        public string LugarProcedencia { get; private set; }
        public string LugarResidencia { get; private set; }
        public string InstitucionEducativa { get; private set; }
        public DateTime Creado { get; private set; }

        public List<Postulacion> Postulaciones { get; private set; } = new();
        public Proyecto Proyecto { get; private set; }
        public List<PropuestaProyecto> ProyectosPostulados { get; private set; } = new();
        public ICollection<Proyecto> ProyectosAprobados { get; private set; } = new List<Proyecto>();
        public List<DocumentoUsuario> Documentos { get; private set; } = new();

        protected Usuario() { }

        public Usuario(Guid id, string nombre, string correo, RolUsuario rol, string contraseña,
                       string lugarProcedencia, string lugarResidencia, string institucionEducativa)
        {
            Id = id == Guid.Empty ? Guid.NewGuid() : id;
            SetNombre(nombre);
            SetCorreo(correo);
            SetContraseña(contraseña);
            Rol = rol;
            LugarProcedencia = lugarProcedencia;
            LugarResidencia = lugarResidencia;
            InstitucionEducativa = institucionEducativa;
            Creado = DateTime.UtcNow;
        }

        public void SetNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío");
            Nombre = nombre;
        }

        public void SetCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@"))
                throw new ArgumentException("Correo inválido");
            Correo = correo;
        }

        public void CambiarRol(RolUsuario nuevoRol)
        {
            Rol = nuevoRol;
        }

        public void SetContraseña(string contraseña)
        {
            if (string.IsNullOrWhiteSpace(contraseña))
                throw new ArgumentException("La contraseña no puede estar vacía");
            ContraseñaHash = BCrypt.Net.BCrypt.HashPassword(contraseña);
        }

        public void SetLugarProcedencia(string lugar)
        {
            LugarProcedencia = lugar;
        }

        public void SetLugarResidencia(string lugarR)
        {
            LugarResidencia = lugarR;
        }

        public void SetInstitucionEducativa(string institucion)
        {
            InstitucionEducativa = institucion;
        }

        public void AgregarPostulacion(Postulacion postulacion)
        {
            if (postulacion == null)
                throw new ArgumentNullException(nameof(postulacion));
            Postulaciones.Add(postulacion);
        }
        public bool VerificarContraseña(string contraseña)
        {
            return BCrypt.Net.BCrypt.Verify(contraseña, ContraseñaHash);
        }
    }
}