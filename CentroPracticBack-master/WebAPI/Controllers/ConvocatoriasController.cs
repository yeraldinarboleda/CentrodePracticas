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
    public class ConvocatoriasController : ControllerBase
    {
        private readonly IConvocatoriaService _convocatoriaService;
        private readonly IMapper _mapper;

        public ConvocatoriasController(IConvocatoriaService convocatoriaService, IMapper mapper)
        {
            _convocatoriaService = convocatoriaService;
            _mapper = mapper;
        }

        // GET: api/convocatorias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConvocatoriaDto>>> ListarConvocatorias()
        {
            var convocatorias = await _convocatoriaService.ObtenerConvocatoriasAsync();
            var dtos = _mapper.Map<IEnumerable<ConvocatoriaDto>>(convocatorias);
            return Ok(dtos);
        }

        // GET: api/convocatorias/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ConvocatoriaDto>> ObtenerConvocatoriaPorId(Guid id)
        {
            var convocatoria = await _convocatoriaService.ObtenerConvocatoriaPorIdAsync(id);
            if (convocatoria == null)
                return NotFound();
            var dto = _mapper.Map<ConvocatoriaDto>(convocatoria);
            return Ok(dto);
        }

        // POST: api/convocatorias
        [HttpPost]
        public async Task<ActionResult<ConvocatoriaDto>> CrearConvocatoria([FromBody] CrearConvocatoriaDto dto)
        {
            var convocatoria = await _convocatoriaService.CrearConvocatoriaAsync(
                dto.ProyectoId, dto.Descripcion, dto.FechaInicio, dto.FechaFin);
            var resultDto = _mapper.Map<ConvocatoriaDto>(convocatoria);
            return CreatedAtAction(nameof(ObtenerConvocatoriaPorId), new { id = resultDto.Id }, resultDto);
        }

        // PUT: api/convocatorias/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarConvocatoria(Guid id, [FromBody] ActualizarConvocatoriaDto dto)
        {
            var convocatoria = await _convocatoriaService.ObtenerConvocatoriaPorIdAsync(id);
            if (convocatoria == null)
                return NotFound();

            convocatoria.Actualizar( dto.Descripcion, dto.FechaInicio, dto.FechaFin);
            await _convocatoriaService.ActualizarConvocatoriaAsync(convocatoria);
            return NoContent();
        }

        // DELETE: api/convocatorias/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarConvocatoria(Guid id)
        {
            var convocatoria = await _convocatoriaService.ObtenerConvocatoriaPorIdAsync(id);
            if (convocatoria == null)
                return NotFound();

            await _convocatoriaService.EliminarConvocatoriaAsync(id);
            return NoContent();
        }

        // GET: api/convocatorias/activas
        [HttpGet("activas")]
        public async Task<ActionResult<IEnumerable<ConvocatoriaDto>>> ListarConvocatoriasActivas()
        {
            var convocatorias = await _convocatoriaService.ObtenerConvocatoriasAsync();
            var activas = _mapper.Map<IEnumerable<ConvocatoriaDto>>(convocatorias).Where(c => c.EstaActiva);
            return Ok(activas);
        }

    }
}