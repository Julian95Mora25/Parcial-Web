using ParcialJMR2026.Interfaces;
using ParcialJMR2026.Models;
using ParcialJMR2026.Models.DTOs;

namespace ParcialJMR2026.Services
{
    public class PreguntaService : IPreguntaService
    {
        private readonly IPreguntaDAO _preguntaDAO;

        public PreguntaService(IPreguntaDAO preguntaDAO)
        {
            _preguntaDAO = preguntaDAO;
        }

        public async Task<PreguntaResponseDto> CrearPreguntaAsync(CrearPreguntaDto dto)
        {
            var pregunta = new Pregunta
            {
                Enunciado = dto.Enunciado,
                Categoria = dto.Categoria,
                Estado = "Sin Resolver"
            };

            var creada = await _preguntaDAO.CrearAsync(pregunta);

            return new PreguntaResponseDto
            {
                Id = creada.Id,
                Enunciado = creada.Enunciado,
                Categoria = creada.Categoria,
                Estado = creada.Estado
            };
        }

        public async Task<IEnumerable<PreguntaResponseDto>> ListarPorEstadoAsync(string estado)
        {
            var preguntas = await _preguntaDAO.ListarPorEstadoAsync(estado);

            return preguntas.Select(p => new PreguntaResponseDto
            {
                Id = p.Id,
                Enunciado = p.Enunciado,
                Categoria = p.Categoria,
                Estado = p.Estado
            });
        }

        public async Task<Pregunta?> ObtenerPorIdAsync(int id)
        {
            return await _preguntaDAO.ObtenerPorIdAsync(id);
        }
    }
}
