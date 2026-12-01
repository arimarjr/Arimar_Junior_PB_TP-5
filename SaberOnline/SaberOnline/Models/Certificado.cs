namespace SaberOnline.Models
{
    public class Certificado
    {
        public int Id { get; set; }

        public int MatriculaId { get; set; }

        public Matricula? Matricula { get; set; }

        public string CodigoAutenticacao { get; set; } = string.Empty;

        public DateTime DataEmissao { get; set; }

        public static string GerarCodigoAutenticacao(int matriculaId)
        {
            string parte = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            return "CERT-SABER-" + matriculaId + "-" + parte;
        }
    }
}
