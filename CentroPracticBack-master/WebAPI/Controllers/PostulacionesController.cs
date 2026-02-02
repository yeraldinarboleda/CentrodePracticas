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
    [Route("api/[controller]")]
    public class PostulacionesController : ControllerBase
    {
        private readonly IPostulacionService _postulacionService;
        private readonly IMapper _mapper;

        public PostulacionesController(IPostulacionService postulacionService, IMapper mapper)
        {
            _postulacionService = postulacionService;
            _mapper = mapper;
        }

        // POST: api/postulaciones
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearPostulacionDto dto)
        {
            if (!Enum.TryParse<Modalidad>(dto.Modalidad, true, out var modalidad))
                return BadRequest("Modalidad no válida.");

            var postulacion = new Postulacion(
                dto.UsuarioId,
                dto.Mensaje,
                modalidad,
                dto.ConvocatoriaId
            );

            await _postulacionService.CrearPostulacionAsync(postulacion);
            var resultDto = _mapper.Map<PostulacionDto>(postulacion);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultDto.Id }, resultDto);
        }

        // GET: api/postulaciones/usuario/{usuarioId}
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<PostulacionDto>>> ObtenerPorUsuario(Guid usuarioId)
        {
            var postulaciones = await _postulacionService.ObtenerPorUsuarioIdAsync(usuarioId);
            var dtos = _mapper.Map<IEnumerable<PostulacionDto>>(postulaciones);
            return Ok(dtos);
        }

        // GET: api/postulaciones/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PostulacionDto>> ObtenerPorId(Guid id)
        {
            var postulacion = await _postulacionService.ObtenerPorIdAsync(id);
            if (postulacion == null)
                return NotFound();
            var dto = _mapper.Map<PostulacionDto>(postulacion);
            return Ok(dto);
        }

        // PUT: api/postulaciones/estado
        [HttpPut("estado")]
        public async Task<IActionResult> CambiarEstado([FromBody] ActualizarEstadoPostulacionDto dto)
        {
            var postulacion = await _postulacionService.ObtenerPorIdAsync(dto.PostulacionId);
            if (postulacion == null)
                return NotFound();

            if (!Enum.TryParse<EstadoPostulacion>(dto.NuevoEstado, true, out var nuevoEstado))
                return BadRequest("Estado no válido.");

            await _postulacionService.ActualizarEstadoAsync(dto.PostulacionId, nuevoEstado);
            return NoContent();
        }

        // DELETE: api/postulaciones/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var postulacion = await _postulacionService.ObtenerPorIdAsync(id);
            if (postulacion == null)
                return NotFound();

            await _postulacionService.EliminarAsync(id);
            return NoContent();
        }
    }
}