using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public UsuariosController(IUsuarioService usuarioService, IMapper mapper)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
        }

        // POST: api/usuarios
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearUsuarioDto dto)
        {
            var usuario = new Usuario(
                Guid.NewGuid(),
                dto.Nombre,
                dto.Correo,
                Enum.Parse<RolUsuario>(dto.Rol),
                dto.Contraseña,
                dto.LugarProcedencia,
                dto.LugarResidencia,
                dto.InstitucionEducativa
            );
            await _usuarioService.CrearUsuarioAsync(usuario);
            var resultDto = _mapper.Map<UsuarioDto>(usuario);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultDto.Id }, resultDto);
        }

        // GET: api/usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioDto>>> Listar()
        {
            var usuarios = await _usuarioService.ObtenerUsuariosAsync();
            var dtos = _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
            return Ok(dtos);
        }

        // GET: api/usuarios/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDto>> ObtenerPorId(Guid id)
        {
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(id);
            if (usuario == null)
                return NotFound();
            var dto = _mapper.Map<UsuarioDto>(usuario);
            return Ok(dto);
        }

        // GET: api/usuarios/buscar?nombre=texto
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<UsuarioDto>>> BuscarPorNombre([FromQuery] string nombre)
        {
            var usuarios = await _usuarioService.BuscarPorNombreAsync(nombre);
            var dtos = _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
            return Ok(dtos);
        }

        // PUT: api/usuarios
        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] ActualizarUsuarioDto dto)
        {
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(dto.Id);
            if (usuario == null)
                return NotFound();

            usuario.SetNombre(dto.Nombre);
            usuario.SetCorreo(dto.Correo);
            usuario.CambiarRol(Enum.Parse<RolUsuario>(dto.Rol));
            usuario.SetLugarProcedencia(dto.LugarProcedencia);
            usuario.SetLugarResidencia(dto.LugarResidencia);
            usuario.SetInstitucionEducativa(dto.InstitucionEducativa);

            await _usuarioService.ActualizarUsuarioAsync(usuario);

            return NoContent();
        }

        // DELETE: api/usuarios/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(id);
            if (usuario == null)
                return NotFound();

            await _usuarioService.EliminarUsuarioAsync(id);
            return NoContent();
        }

        // GET: api/usuarios/correo/{correo}
        [HttpGet("correo/{correo}")]
        public async Task<ActionResult<UsuarioDto>> ObtenerPorCorreo(string correo)
        {
            var usuario = await _usuarioService.ObtenerUsuarioPorCorreoAsync(correo);
            if (usuario == null)
                return NotFound();
            var dto = _mapper.Map<UsuarioDto>(usuario);
            return Ok(dto);
        }

        // GET: api/usuarios/porcentajes-ciudades
        [HttpGet("porcentajes-ciudades")]
        public async Task<ActionResult<object>> ObtenerPorcentajesPorCiudades()
        {
            var usuarios = await _usuarioService.ObtenerUsuariosAsync();

            // Solo estudiantes
            var estudiantes = usuarios.Where(u => u.Rol != RolUsuario.administrador).ToList();
            int total = estudiantes.Count;

            if (total == 0)
                return Ok(new { Procedencia = new Dictionary<string, double>(), Residencia = new Dictionary<string, double>() });

            // Porcentajes por procedencia
            var porcentajesProcedencia = estudiantes
                .GroupBy(u => u.LugarProcedencia)
                .ToDictionary(
                    g => g.Key ?? "Desconocido",
                    g => Math.Round((g.Count() * 100.0) / total, 2)
                );

            // Porcentajes por residencia
            var porcentajesResidencia = estudiantes
                .GroupBy(u => u.LugarResidencia)
                .ToDictionary(
                    g => g.Key ?? "Desconocido",
                    g => Math.Round((g.Count() * 100.0) / total, 2)
                );

            return Ok(new
            {
                Procedencia = porcentajesProcedencia,
                Residencia = porcentajesResidencia
            });
        }
    }
}