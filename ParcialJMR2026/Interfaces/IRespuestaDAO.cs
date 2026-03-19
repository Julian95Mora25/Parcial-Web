using ParcialJMR2026.Models;

namespace ParcialJMR2026.Interfaces
{
    public interface IRespuestaDAO
    {
        Task<Respuesta> CrearAsync(Respuesta respuesta);
    }
}
