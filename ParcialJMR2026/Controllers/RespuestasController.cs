using Microsoft.AspNetCore.Mvc;
using ParcialJMR2026.Interfaces;
using ParcialJMR2026.Models.DTOs;

namespace ParcialJMR2026.Controllers
{
    [ApiController]
    [Route("api/respuestas")]
    public class RespuestasController : ControllerBase
    {
        private readonly IRespuestaService _respuestaService;

        public RespuestasController(IRespuestaService respuestaService)
        {
            _respuestaService = respuestaService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearRespuesta([FromBody] CrearRespuestaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var resultado = await _respuestaService.CrearRespuestaAsync(dto);
                return StatusCode(StatusCodes.Status201Created, resultado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }
    }
}
