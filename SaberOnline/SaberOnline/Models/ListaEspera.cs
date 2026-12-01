namespace SaberOnline.Models
{
    public class ListaEspera
    {
        public int Id { get; set; }

        public int AlunoId { get; set; }

        public Aluno? Aluno { get; set; }

        public int CursoId { get; set; }

        public Curso? Curso { get; set; }

        public DateTime DataSolicitacao { get; set; }

        public int Posicao { get; set; }

        public void AtualizarPosicao(int novaPosicao)
        {
            Posicao = novaPosicao;
        }
    }
}
