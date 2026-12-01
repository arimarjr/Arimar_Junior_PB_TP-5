namespace SaberOnline.Services
{
    public class ResultadoOperacao
    {
        public bool Sucesso { get; set; }

        public string Mensagem { get; set; } = string.Empty;

        public bool FoiParaListaEspera { get; set; }

        public static ResultadoOperacao Ok(string mensagem)
        {
            return new ResultadoOperacao { Sucesso = true, Mensagem = mensagem };
        }

        public static ResultadoOperacao Erro(string mensagem)
        {
            return new ResultadoOperacao { Sucesso = false, Mensagem = mensagem };
        }
    }
}
