namespace SaberOnline.Services
{
    public class ItemRelatorio
    {
        public string Curso { get; set; } = string.Empty;

        public int Cursando { get; set; }

        public int Concluidos { get; set; }

        public int Cancelados { get; set; }

        public int NaFila { get; set; }

        public double ValorRecebido { get; set; }

        public double NotaMedia { get; set; }
    }
}
