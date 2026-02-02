using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuario> CrearUsuarioAsync(Usuario usuario);
        Task<Usuario> ObtenerUsuarioPorIdAsync(Guid id);
        Task<IEnumerable<Usuario>> ObtenerUsuariosAsync();
        Task ActualizarUsuarioAsync(Usuario usuario);
        Task EliminarUsuarioAsync(Guid id);
        Task CambiarRolAsync(Guid id, RolUsuario nuevoRol);
        Task<Usuario> ObtenerUsuarioPorCorreoAsync(string correo);
        Task<IEnumerable<Usuario>> BuscarPorNombreAsync(string nombre);
        
    }
}
