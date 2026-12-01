namespace SaberOnline.Models
{
    public class Matricula
    {
        public int Id { get; set; }

        public int AlunoId { get; set; }

        public Aluno? Aluno { get; set; }

        public int CursoId { get; set; }

        public Curso? Curso { get; set; }

        public DateTime DataInicio { get; set; }

        public DateTime? DataCancelamento { get; set; }

        public string Situacao { get; set; } = "Cursando";

        public double PercentualConclusao { get; set; }

        public string StatusPagamento { get; set; } = "PENDENTE";

        public double ValorPago { get; set; }

        public Certificado? Certificado { get; set; }

        public Avaliacao? Avaliacao { get; set; }

        public void ConfirmarPagamento(double valor)
        {
            ValorPago = valor;
            StatusPagamento = "PAGO";
        }

        public void ConcluirMatricula()
        {
            Situacao = "Concluido";
            PercentualConclusao = 100;
        }

        public void CancelarMatricula()
        {
            Situacao = "Cancelado";
            DataCancelamento = DateTime.Now;
        }
    }
}
