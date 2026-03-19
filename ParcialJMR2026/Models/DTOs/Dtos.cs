namespace ParcialJMR2026.Models.DTOs
{
    public class CrearPreguntaDto
    {
        public string Enunciado { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
    }

    public class PreguntaResponseDto
    {
        public int Id { get; set; }
        public string Enunciado { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }

    public class CrearRespuestaDto
    {
        public string Contenido { get; set; } = string.Empty;
        public int PreguntaId { get; set; }
    }

    public class RespuestaResponseDto
    {
        public int Id { get; set; }
        public string Contenido { get; set; } = string.Empty;
        public int PreguntaId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string PreguntaEnunciado { get; set; } = string.Empty;
    }
}
