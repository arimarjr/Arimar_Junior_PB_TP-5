using System.ComponentModel.DataAnnotations;

namespace SaberOnline.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Area { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Nivel { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int CargaHoraria { get; set; }

        [Range(0, 500)]
        public int Vagas { get; set; }

        [Range(0, 100000)]
        public double Preco { get; set; }

        public double NotaMedia { get; set; } = 0;

        public List<Matricula> Matriculas { get; set; } = new List<Matricula>();

        public List<ListaEspera> ListaEspera { get; set; } = new List<ListaEspera>();

        public bool TemVagaDisponivel()
        {
            return Vagas > 0;
        }

        public void DecrementarVaga()
        {
            if (Vagas > 0)
            {
                Vagas--;
            }
        }

        public void IncrementarVaga()
        {
            Vagas++;
        }

        public void RecalcularNotaMedia(List<int> notas)
        {
            if (notas == null || notas.Count == 0)
            {
                NotaMedia = 0;
                return;
            }

            NotaMedia = Math.Round(notas.Average(), 1);
        }
    }
}
