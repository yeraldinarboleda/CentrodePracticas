using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Services
{
    public class AuthService : IAuthApplicationService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IUsuarioRepository usuarioRepository, JwtTokenGenerator jwtTokenGenerator)
        {
            _usuarioRepository = usuarioRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginUsuarioDto dto)
        {
            var usuario = await _usuarioRepository.ObtenerPorCorreoAsync(dto.Correo);

            if (usuario == null || !usuario.VerificarContraseña(dto.Contraseña))
                return null; 

            var token = _jwtTokenGenerator.GenerateToken(usuario);

            return new LoginResponseDto
            {
                UsuarioId = usuario.Id,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                Rol = usuario.Rol.ToString(),
                Token = token
            };
        }
    }
}