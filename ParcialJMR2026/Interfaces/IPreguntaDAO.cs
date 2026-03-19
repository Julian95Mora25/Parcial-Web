using ParcialJMR2026.Models;

namespace ParcialJMR2026.Interfaces
{
    public interface IPreguntaDAO
    {
        Task<Pregunta> CrearAsync(Pregunta pregunta);
        Task<IEnumerable<Pregunta>> ListarPorEstadoAsync(string estado);
        Task<Pregunta?> ObtenerPorIdAsync(int id);
        Task ActualizarAsync(Pregunta pregunta);
    }
}
