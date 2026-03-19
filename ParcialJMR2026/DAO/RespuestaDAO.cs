using ParcialJMR2026.Data;
using ParcialJMR2026.Interfaces;
using ParcialJMR2026.Models;

namespace ParcialJMR2026.DAO
{
    public class RespuestaDAO : IRespuestaDAO
    {
        private readonly ApplicationDbContext _context;

        public RespuestaDAO(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Respuesta> CrearAsync(Respuesta respuesta)
        {
            _context.Respuestas.Add(respuesta);
            await _context.SaveChangesAsync();
            return respuesta;
        }
    }
}
