using Microsoft.EntityFrameworkCore;
using ParcialJMR2026.Data;
using ParcialJMR2026.Interfaces;
using ParcialJMR2026.Models;

namespace ParcialJMR2026.DAO
{
    public class PreguntaDAO : IPreguntaDAO
    {
        private readonly ApplicationDbContext _context;

        public PreguntaDAO(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Pregunta> CrearAsync(Pregunta pregunta)
        {
            _context.Preguntas.Add(pregunta);
            await _context.SaveChangesAsync();
            return pregunta;
        }

        public async Task<IEnumerable<Pregunta>> ListarPorEstadoAsync(string estado)
        {
            return await _context.Preguntas
                .Where(p => p.Estado.ToLower() == estado.ToLower())
                .ToListAsync();
        }

        public async Task<Pregunta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Preguntas.FindAsync(id);
        }

        public async Task ActualizarAsync(Pregunta pregunta)
        {
            _context.Preguntas.Update(pregunta);
            await _context.SaveChangesAsync();
        }
    }
}
