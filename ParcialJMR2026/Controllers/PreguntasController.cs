using Microsoft.AspNetCore.Mvc;
using ParcialJMR2026.Interfaces;
using ParcialJMR2026.Models.DTOs;

namespace ParcialJMR2026.Controllers
{
    [ApiController]
    [Route("api/preguntas")]
    public class PreguntasController : ControllerBase
    {
        private readonly IPreguntaService _preguntaService;

        public PreguntasController(IPreguntaService preguntaService)
        {
            _preguntaService = preguntaService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearPregunta([FromBody] CrearPreguntaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado = await _preguntaService.CrearPreguntaAsync(dto);
            return StatusCode(StatusCodes.Status201Created, resultado);
        }

        [HttpGet("{estado}")]
        public async Task<IActionResult> ListarPorEstado(string estado)
        {
            var estadoNormalizado = estado.Trim().ToLower() switch
            {
                "resuelta" => "Resuelta",
                "resueltas" => "Resuelta",
                "sinresolver" => "Sin Resolver",
                "sin resolver" => "Sin Resolver",
                _ => string.Empty
            };

            if (string.IsNullOrWhiteSpace(estadoNormalizado))
            {
                return BadRequest(new { mensaje = "Use Resueltas o Sin Resolver." });
            }

            var preguntas = await _preguntaService.ListarPorEstadoAsync(estadoNormalizado);
            return Ok(preguntas);
        }
    }
}
