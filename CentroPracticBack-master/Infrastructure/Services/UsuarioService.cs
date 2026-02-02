using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Usuario> CrearUsuarioAsync(Usuario usuario)
        {
            await _usuarioRepository.AgregarAsync(usuario);
            return usuario;
        }

        public async Task<Usuario> ObtenerUsuarioPorIdAsync(Guid usuarioId)
        {
            var usuario = await _usuarioRepository.ObtenerPorIdAsync(usuarioId);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado.");
            return usuario;
        }

        public async Task<IEnumerable<Usuario>> ObtenerUsuariosAsync()
        {
            return await _usuarioRepository.ObtenerTodosAsync();
        }

        public async Task ActualizarUsuarioAsync(Usuario usuario)
        {
            await _usuarioRepository.ActualizarAsync(usuario);
        }

        public async Task EliminarUsuarioAsync(Guid usuarioId)
        {
            await _usuarioRepository.EliminarAsync(usuarioId);
        }

        public async Task CambiarRolAsync(Guid usuarioId, RolUsuario nuevoRol)
        {
            var usuario = await _usuarioRepository.ObtenerPorIdAsync(usuarioId);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado.");
            usuario.CambiarRol(nuevoRol);
            await _usuarioRepository.ActualizarAsync(usuario);
        }

        public async Task<Usuario> ObtenerUsuarioPorCorreoAsync(string correo)
        {
            var usuario = await _usuarioRepository.ObtenerPorCorreoAsync(correo);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado.");
            return usuario;
        }
        
        public async Task<IEnumerable<Usuario>> BuscarPorNombreAsync(string nombre)
        {
            return await _usuarioRepository.BuscarPorNombreAsync(nombre);
        }
        
    }
}