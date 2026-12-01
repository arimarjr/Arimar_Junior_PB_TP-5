using System.ComponentModel.DataAnnotations;

namespace SaberOnline.Models
{
    public class Aluno
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Telefone { get; set; } = string.Empty;

        public DateTime DataNascimento { get; set; }

        public string Situacao { get; set; } = "Ativo";

        public List<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}
