using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        Task AgregarAsync(Usuario usuario);
        Task ActualizarAsync(Usuario usuario);
        Task<Usuario?> ObtenerPorIdAsync(Guid id);
        Task<Usuario?> ObtenerPorCorreoAsync(string correo);
        Task<IEnumerable<Usuario>> ObtenerTodosAsync();
        Task EliminarAsync(Guid id);
        Task<IEnumerable<Usuario>> BuscarPorNombreAsync(string nombre);
    }
}