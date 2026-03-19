using ParcialJMR2026.Interfaces;
using ParcialJMR2026.Models;
using ParcialJMR2026.Models.DTOs;

namespace ParcialJMR2026.Services
{
    public class RespuestaService : IRespuestaService
    {
        private readonly IRespuestaDAO _respuestaDAO;
        private readonly IPreguntaDAO _preguntaDAO;

        public RespuestaService(IRespuestaDAO respuestaDAO, IPreguntaDAO preguntaDAO)
        {
            _respuestaDAO = respuestaDAO;
            _preguntaDAO = preguntaDAO;
        }

        public async Task<RespuestaResponseDto> CrearRespuestaAsync(CrearRespuestaDto dto)
        {
            var pregunta = await _preguntaDAO.ObtenerPorIdAsync(dto.PreguntaId);

            if (pregunta == null)
            {
                throw new KeyNotFoundException("La pregunta no existe.");
            }

            var respuesta = new Respuesta
            {
                Contenido = dto.Contenido,
                PreguntaId = dto.PreguntaId,
                FechaCreacion = DateTime.Now
            };

            var creada = await _respuestaDAO.CrearAsync(respuesta);

            await CambiarEstadoPreguntaAsync(pregunta);

            return new RespuestaResponseDto
            {
                Id = creada.Id,
                Contenido = creada.Contenido,
                PreguntaId = creada.PreguntaId,
                FechaCreacion = creada.FechaCreacion,
                PreguntaEnunciado = pregunta.Enunciado
            };
        }

        private async Task CambiarEstadoPreguntaAsync(Pregunta pregunta)
        {
            pregunta.Estado = "Resuelta";
            await _preguntaDAO.ActualizarAsync(pregunta);
        }
    }
}
