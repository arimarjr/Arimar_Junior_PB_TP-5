using System.ComponentModel.DataAnnotations;

namespace SaberOnline.Models
{
    public class Avaliacao
    {
        public int Id { get; set; }

        public int MatriculaId { get; set; }

        public Matricula? Matricula { get; set; }

        [Range(1, 5)]
        public int Nota { get; set; }

        [MaxLength(300)]
        public string? Comentario { get; set; }

        public DateTime DataAvaliacao { get; set; }

        public static bool ValidarNota(int nota)
        {
            return nota >= 1 && nota <= 5;
        }
    }
}
