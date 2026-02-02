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
    [Route("api/proyectos")]
    public class ProyectosController : ControllerBase
    {
        private readonly IProyectoService _proyectoService;
        private readonly IMapper _mapper;

        public ProyectosController(IProyectoService proyectoService, IMapper mapper)
        {
            _proyectoService = proyectoService;
            _mapper = mapper;
        }

        // POST: api/proyectos
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearProyectoDto dto)
        {
            var proyecto = await _proyectoService.CrearProyectoAsync(dto.UsuarioCreadorId, dto.Titulo, dto.Descripcion);
            var resultDto = _mapper.Map<ProyectoDto>(proyecto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultDto.Id }, resultDto);
        }

        // POST: api/proyectos/completo
        [HttpPost("completo")]
        public async Task<IActionResult> CrearCompleto([FromBody] CrearProyectoCompletoDto dto)
        {
            var proyecto = new Proyecto(dto.CreadoPorId, dto.Titulo, dto.Descripcion);

            // Sobrescribe los valores si se proporcionan
            if (dto.FechaCreacion.HasValue)
                typeof(Proyecto).GetProperty("FechaCreacion").SetValue(proyecto, dto.FechaCreacion.Value);

            if (dto.AprobadoPorId.HasValue)
                typeof(Proyecto).GetProperty("AprobadoPorId").SetValue(proyecto, dto.AprobadoPorId.Value);

            if (dto.AprobadoEn.HasValue)
                typeof(Proyecto).GetProperty("AprobadoEn").SetValue(proyecto, dto.AprobadoEn.Value);

            proyecto.CambiarEstado(dto.Estado);

            await _proyectoService.CrearProyectoCompletoAsync(proyecto);
            var resultDto = _mapper.Map<ProyectoDto>(proyecto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultDto.Id }, resultDto);
        }

        // GET: api/proyectos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProyectoDto>>> ListarTodos()
        {
            var proyectos = await _proyectoService.ObtenerProyectosActivosAsync();
            var dtos = _mapper.Map<IEnumerable<ProyectoDto>>(proyectos);
            return Ok(dtos);
        }

        // GET: api/proyectos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProyectoDto>> ObtenerPorId(Guid id)
        {
            var proyecto = await _proyectoService.ObtenerProyectoPorIdAsync(id);
            if (proyecto == null)
                return NotFound();
            var dto = _mapper.Map<ProyectoDto>(proyecto);
            return Ok(dto);
        }

        // GET: api/proyectos/usuario/{usuarioId}
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<ProyectoDto>>> ObtenerPorUsuario(Guid usuarioId)
        {
            var proyectos = await _proyectoService.ObtenerProyectosPorUsuarioAsync(usuarioId);
            var dtos = _mapper.Map<IEnumerable<ProyectoDto>>(proyectos);
            return Ok(dtos);
        }

        // PUT: api/proyectos
        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] ActualizarProyectoDto dto)
        {
            var proyecto = await _proyectoService.ObtenerProyectoPorIdAsync(dto.Id);
            if (proyecto == null)
                return NotFound();

            // Actualiza solo los campos necesarios
            proyecto.SetTitulo(dto.Titulo);
            proyecto.SetDescripcion(dto.Descripcion);
            await _proyectoService.ActualizarProyectoAsync(proyecto);

            return NoContent();
        }

        // DELETE: api/proyectos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var proyecto = await _proyectoService.ObtenerProyectoPorIdAsync(id);
            if (proyecto == null)
                return NotFound();

            await _proyectoService.EliminarProyectoAsync(id);
            return NoContent();
        }

        // POST: api/proyectos/asignar-usuario
        [HttpPost("asignar-usuario")]
        public async Task<IActionResult> AsignarUsuario([FromBody] UsuarioProyectoDto dto)
        {
            await _proyectoService.AsignarUsuarioAsync(dto.ProyectoId, dto.UsuarioId, Enum.Parse<RolEnProyecto>(dto.Rol));
            return NoContent();
        }

        // POST: api/proyectos/aprobar/{id}
        [HttpPost("aprobar/{id}")]
        public async Task<IActionResult> Aprobar(Guid id, [FromQuery] Guid usuarioAprobadorId)
        {
            await _proyectoService.AprobarProyectoAsync(id, usuarioAprobadorId);
            return NoContent();
        }
    }
}