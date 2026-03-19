namespace ParcialJMR2026.Models
{
    public class Pregunta
    {
        public int Id { get; set; }
        public string Enunciado { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Estado { get; set; } = "Sin Resolver";
        public ICollection<Respuesta> Respuestas { get; set; } = new List<Respuesta>();
    }
}
