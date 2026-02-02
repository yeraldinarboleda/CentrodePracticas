using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using WebAPI.DTOs;



namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentosController : ControllerBase
    {
        private readonly IDocumentoService _documentoService;
        private readonly IMapper _mapper;

        public DocumentosController(IDocumentoService documentoService, IMapper mapper)
        {
            _documentoService = documentoService;
            _mapper = mapper;
        }

        // GET: api/documentos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentoUsuarioDto>> ObtenerDocumentoPorId(Guid id)
        {
            var documento = await _documentoService.ObtenerDocumentoPorIdAsync(id);
            if (documento == null)
                return NotFound();
            var dto = _mapper.Map<DocumentoUsuarioDto>(documento);
            return Ok(dto);
        }

        // GET: api/documentos/usuario/{usuarioId}
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<DocumentoUsuarioDto>>> ObtenerDocumentosPorUsuario(Guid usuarioId)
        {
            var documentos = await _documentoService.ObtenerDocumentosPorUsuarioAsync(usuarioId);
            var dtos = _mapper.Map<IEnumerable<DocumentoUsuarioDto>>(documentos);
            return Ok(dtos);
        }

        // POST: api/documentos
        [HttpPost]
        public async Task<ActionResult<DocumentoUsuarioDto>> SubirDocumento([FromBody] CrearDocumentoDto dto)
        {
            var documento = new DocumentoUsuario
            {
                Id = Guid.NewGuid(),
                UsuarioId = dto.UsuarioId,
                NombreArchivo = dto.Nombre,
                TipoDocumento = dto.TipoDocumento,
                UrlArchivo = dto.UrlArchivo,
                FechaSubida = dto.FechaSubida,
                EstadoAprobacion = EstadoAprobacionDocumento.Pendiente
            };

            var creado = await _documentoService.SubirDocumentoAsync(documento);
            var resultDto = _mapper.Map<DocumentoUsuarioDto>(creado);
            return CreatedAtAction(nameof(ObtenerDocumentoPorId), new { id = resultDto.Id }, resultDto);
        }

        // PUT: api/documentos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarDocumento(Guid id, [FromBody] ActualizarDocumentoDto dto)
        {
            var documento = await _documentoService.ObtenerDocumentoPorIdAsync(id);
            if (documento == null)
                return NotFound();

            documento.NombreArchivo = dto.Nombre;
            documento.TipoDocumento = dto.TipoDocumento;
            documento.UrlArchivo = dto.UrlArchivo;
            documento.EstadoAprobacion = Enum.Parse<EstadoAprobacionDocumento>(dto.EstadoAprobacion);

            await _documentoService.SubirDocumentoAsync(documento);
            return NoContent();
        }

        // DELETE: api/documentos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarDocumento(Guid id)
        {
            await _documentoService.EliminarDocumentoAsync(id);
            return NoContent();
        }

        // GET: api/documentos/{id}/descargar
        [HttpGet("{id}/descargar")]
        public async Task<IActionResult> DescargarDocumento(Guid id)
        {
            var documento = await _documentoService.ObtenerDocumentoPorIdAsync(id);
            if (documento == null)
                return NotFound();

            return Redirect(documento.UrlArchivo);
        }

        [HttpPost("subir")]
        public async Task<IActionResult> SubirArchivo([FromForm] SubirDocumentoArchivoDto dto)
        {
            var archivo = dto.Archivo;

            if (archivo == null || archivo.Length == 0)
                return BadRequest("Archivo vacío");

            var nombreArchivo = Guid.NewGuid() + Path.GetExtension(archivo.FileName);
            var ruta = Path.Combine("Uploads", nombreArchivo);

            using (var stream = new FileStream(ruta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            var url = $"http://localhost:5000/uploads/{nombreArchivo}";

            var documento = new DocumentoUsuario(
                dto.UsuarioId,
                archivo.FileName,
                dto.TipoDocumento,
                url
            );

            await _documentoService.SubirDocumentoAsync(documento);

            return Ok();
        }

        // GET: api/documentos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentoUsuarioDto>>> ObtenerTodos()
        {
            var documentos = await _documentoService.ObtenerTodosAsync();
            var dtos = _mapper.Map<IEnumerable<DocumentoUsuarioDto>>(documentos);
            return Ok(dtos);
        }

        // PUT api/documentos/{id}/aprobar
        [HttpPut("{id}/aprobar")]
        public async Task<IActionResult> Aprobar(Guid id)
        {
            await _documentoService.AprobarDocumentoAsync(id);
            return NoContent();
        }

        // PUT api/documentos/{id}/rechazar
        [HttpPut("{id}/rechazar")]
        public async Task<IActionResult> Rechazar(Guid id)
        {
            await _documentoService.RechazarDocumentoAsync(id);
            return NoContent();
        }


    }
}