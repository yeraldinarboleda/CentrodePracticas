using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/autenticacion")]
    public class AutenticacionController : ControllerBase
    {
        private readonly IAuthApplicationService _authService;

        public AutenticacionController(IAuthApplicationService authService)
        {
            _authService = authService;
        }

        // POST: api/autenticacion/login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginUsuarioDto dto)
        {
            var response = await _authService.LoginAsync(dto);

            if (response == null)
                return Unauthorized("Correo o contraseña incorrectos.");

            return Ok(response);
        }
    }
}