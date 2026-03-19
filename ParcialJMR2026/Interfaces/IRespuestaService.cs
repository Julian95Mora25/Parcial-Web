using ParcialJMR2026.Models.DTOs;

namespace ParcialJMR2026.Interfaces
{
    public interface IRespuestaService
    {
        Task<RespuestaResponseDto> CrearRespuestaAsync(CrearRespuestaDto dto);
    }
}
