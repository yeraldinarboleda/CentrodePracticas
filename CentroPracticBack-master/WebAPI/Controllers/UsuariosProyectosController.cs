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
    [Route("api/usuarios-proyectos")]
    public class UsuariosProyectosController : ControllerBase
    {
        private readonly IUsuarioProyectoService _usuarioProyectoService;
        private readonly IMapper _mapper;

        public UsuariosProyectosController(IUsuarioProyectoService usuarioProyectoService, IMapper mapper)
        {
            _usuarioProyectoService = usuarioProyectoService;
            _mapper = mapper;
        }

        // POST: api/usuarios-proyectos
        [HttpPost]
        public async Task<IActionResult> Asignar([FromBody] AsignarUsuarioProyectoDto dto)
        {
            var usuarioProyecto = new UsuarioProyecto(dto.UsuarioId, dto.ProyectoId, Enum.Parse<RolEnProyecto>(dto.Rol));
            await _usuarioProyectoService.AsignarUsuarioAProyectoAsync(usuarioProyecto);
            var resultDto = _mapper.Map<UsuarioProyectoDto>(usuarioProyecto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultDto.Id }, resultDto);
        }

        // GET: api/usuarios-proyectos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioProyectoDto>> ObtenerPorId(Guid id)
        {
            var usuarioProyecto = await _usuarioProyectoService.ObtenerPorIdAsync(id);
            if (usuarioProyecto == null)
                return NotFound();

            var dto = _mapper.Map<UsuarioProyectoDto>(usuarioProyecto);
            return Ok(dto);
        }

        // GET: api/usuarios-proyectos/proyecto/{id}
        [HttpGet("proyecto/{id}")]
        public async Task<ActionResult<IEnumerable<UsuarioProyectoDto>>> ObtenerUsuariosPorProyecto(Guid id)
        {
            var usuarios = await _usuarioProyectoService.ObtenerUsuariosPorProyectoAsync(id);
            var dtos = _mapper.Map<IEnumerable<UsuarioProyectoDto>>(usuarios);
            return Ok(dtos);
        }

        // GET: api/usuarios-proyectos/usuario/{id}
        [HttpGet("usuario/{id}")]
        public async Task<ActionResult<IEnumerable<UsuarioProyectoDto>>> ObtenerProyectosPorUsuario(Guid id)
        {
            var proyectos = await _usuarioProyectoService.ObtenerProyectosPorUsuarioAsync(id);
            var dtos = _mapper.Map<IEnumerable<UsuarioProyectoDto>>(proyectos);
            return Ok(dtos);
        }

        // PUT: api/usuarios-proyectos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> CambiarRol(Guid id, [FromBody] ActualizarUsuarioProyectoDto dto)
        {
            // No tienes un método directo para obtener por Id, así que busca en ambos extremos
            var usuarioProyectos = await _usuarioProyectoService.ObtenerUsuariosPorProyectoAsync(Guid.Empty);
            var usuarioProyecto = usuarioProyectos != null ?
                System.Linq.Enumerable.FirstOrDefault(usuarioProyectos, up => up.Id == id) : null;

            if (usuarioProyecto == null)
            {
                var proyectosUsuario = await _usuarioProyectoService.ObtenerProyectosPorUsuarioAsync(Guid.Empty);
                usuarioProyecto = proyectosUsuario != null ?
                    System.Linq.Enumerable.FirstOrDefault(proyectosUsuario, up => up.Id == id) : null;
            }

            if (usuarioProyecto == null)
                return NotFound();

            usuarioProyecto.CambiarRol(Enum.Parse<RolEnProyecto>(dto.Rol));
            await _usuarioProyectoService.ActualizarUsuarioProyectoAsync(usuarioProyecto);

            return NoContent();
        }

        // DELETE: api/usuarios-proyectos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            await _usuarioProyectoService.EliminarPorIdAsync(id);
            return NoContent();
        }
    }
}