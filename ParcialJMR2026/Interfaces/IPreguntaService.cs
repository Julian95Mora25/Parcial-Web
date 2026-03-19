using ParcialJMR2026.Models;
using ParcialJMR2026.Models.DTOs;

namespace ParcialJMR2026.Interfaces
{
    public interface IPreguntaService
    {
        Task<PreguntaResponseDto> CrearPreguntaAsync(CrearPreguntaDto dto);
        Task<IEnumerable<PreguntaResponseDto>> ListarPorEstadoAsync(string estado);
        Task<Pregunta?> ObtenerPorIdAsync(int id);
    }
}
