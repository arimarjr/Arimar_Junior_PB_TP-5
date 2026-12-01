using System.ComponentModel.DataAnnotations;

namespace SaberOnline.Models
{
    public class Notificacao
    {
        public int Id { get; set; }

        public int AlunoId { get; set; }

        public Aluno? Aluno { get; set; }

        [MaxLength(300)]
        public string Mensagem { get; set; } = string.Empty;

        public DateTime DataEnvio { get; set; }
    }
}
