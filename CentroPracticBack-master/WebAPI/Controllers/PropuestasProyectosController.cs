using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/propuestas-proyecto")]
    public class PropuestasProyectosController : ControllerBase
    {
        private readonly IPropuestaProyectoService _propuestaProyectoService;
        private readonly IMapper _mapper;

        public PropuestasProyectosController(IPropuestaProyectoService propuestaProyectoService, IMapper mapper)
        {
            _propuestaProyectoService = propuestaProyectoService;
            _mapper = mapper;
        }

        // POST: api/propuestas-proyecto
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearPropuestaProyectoDto dto)
        {
            var propuesta = new PropuestaProyecto(dto.UsuarioId, dto.Titulo, dto.Descripcion);
            await _propuestaProyectoService.CrearPropuestaProyectoAsync(propuesta);
            var resultDto = _mapper.Map<PropuestaProyectoDto>(propuesta);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultDto.Id }, resultDto);
        }

        // GET: api/propuestas-proyecto/usuario/{usuarioId}
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<PropuestaProyectoDto>>> ListarPorUsuario(Guid usuarioId)
        {
            var propuestas = await _propuestaProyectoService.ObtenerPorUsuarioIdAsync(usuarioId);
            var dtos = _mapper.Map<IEnumerable<PropuestaProyectoDto>>(propuestas);
            return Ok(dtos);
        }

        // GET: api/propuestas-proyecto/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PropuestaProyectoDto>> ObtenerPorId(Guid id)
        {
            var propuesta = await _propuestaProyectoService.ObtenerPropuestaPorIdAsync(id);
            if (propuesta == null)
                return NotFound();
            var dto = _mapper.Map<PropuestaProyectoDto>(propuesta);
            return Ok(dto);
        }

        // PUT: api/propuestas-proyecto/estado
        [HttpPut("estado")]
        public async Task<IActionResult> CambiarEstado([FromBody] ActualizarEstadoPropuestaDto dto)
        {
            var propuesta = await _propuestaProyectoService.ObtenerPropuestaPorIdAsync(dto.Id);
            if (propuesta == null)
                return NotFound();

            if (dto.Estado == "Aprobada")
                await _propuestaProyectoService.AprobarPropuestaAsync(dto.Id);
            else if (dto.Estado == "Rechazada")
                await _propuestaProyectoService.RechazarPropuestaAsync(dto.Id);
            else
                return BadRequest("Estado no válido.");

            return NoContent();
        }

        // DELETE: api/propuestas-proyecto/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            await _propuestaProyectoService.EliminarPropuestaAsync(id);
            return NoContent();
        }
    }
}