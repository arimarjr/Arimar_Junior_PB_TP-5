using SaberOnline.Models;

namespace SaberOnline.Tests
{
    public class ModelosTests
    {
        [Fact]
        public void Curso_DecrementarVaga_NaoFicaNegativo()
        {
            var curso = new Curso { Vagas = 1 };

            curso.DecrementarVaga();
            curso.DecrementarVaga();

            Assert.Equal(0, curso.Vagas);
            Assert.False(curso.TemVagaDisponivel());
        }

        [Fact]
        public void Curso_RecalcularNotaMedia_CalculaMedia()
        {
            var curso = new Curso();

            curso.RecalcularNotaMedia(new List<int> { 5, 4, 4 });

            Assert.Equal(4.3, curso.NotaMedia);
        }

        [Theory]
        [InlineData(0, false)]
        [InlineData(1, true)]
        [InlineData(5, true)]
        [InlineData(6, false)]
        public void Avaliacao_ValidarNota_AceitaSomenteDeUmACinco(int nota, bool esperado)
        {
            Assert.Equal(esperado, Avaliacao.ValidarNota(nota));
        }

        [Fact]
        public void Certificado_GerarCodigo_ComecaComPrefixo()
        {
            string codigo = Certificado.GerarCodigoAutenticacao(7);

            Assert.StartsWith("CERT-SABER-7-", codigo);
            Assert.Equal("CERT-SABER-7-".Length + 6, codigo.Length);
            Assert.Equal(codigo.ToUpper(), codigo);
        }
    }
}
