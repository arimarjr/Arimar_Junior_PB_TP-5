using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Services;

namespace SaberOnline.Tests
{
    public class MatriculaServiceTests
    {
        private const int Ana = 1;
        private const int Bruno = 2;
        private const int Carla = 3;
        private const int Diego = 4;
        private const int JavaBackEnd = 1;
        private const int GestaoDeProjetos = 3;

        private static SaberOnlineContext CriarContexto()
        {
            var opcoes = new DbContextOptionsBuilder<SaberOnlineContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new SaberOnlineContext(opcoes);
            context.Database.EnsureCreated();
            return context;
        }

        private static async Task<int> MatricularAsync(SaberOnlineContext context, MatriculaService service, int alunoId, int cursoId)
        {
            await service.RealizarMatriculaAsync(alunoId, cursoId);
            return await context.Matriculas
                .Where(m => m.AlunoId == alunoId && m.CursoId == cursoId)
                .OrderByDescending(m => m.Id)
                .Select(m => m.Id)
                .FirstAsync();
        }

        [Fact]
        public async Task Matricular_ComVaga_CriaMatriculaPendenteEDiminuiVaga()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            var resultado = await service.RealizarMatriculaAsync(Carla, JavaBackEnd);

            Assert.True(resultado.Sucesso);
            var matricula = await context.Matriculas.SingleAsync(m => m.AlunoId == Carla && m.CursoId == JavaBackEnd);
            Assert.Equal("Cursando", matricula.Situacao);
            Assert.Equal("PENDENTE", matricula.StatusPagamento);
            Assert.Equal(0, matricula.ValorPago);
            Assert.Equal(19, (await context.Cursos.FindAsync(JavaBackEnd))!.Vagas);
            Assert.True(await context.Notificacoes.AnyAsync(n => n.AlunoId == Carla));
        }

        [Fact]
        public async Task Matricular_CursoLotado_VaiParaListaEsperaNaPosicaoUm()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            var resultado = await service.RealizarMatriculaAsync(Bruno, GestaoDeProjetos);

            Assert.True(resultado.Sucesso);
            var item = await context.ListasEspera.SingleAsync();
            Assert.Equal(Bruno, item.AlunoId);
            Assert.Equal(1, item.Posicao);
            Assert.False(await context.Matriculas.AnyAsync(m => m.AlunoId == Bruno));
            Assert.True(await context.Notificacoes.AnyAsync(n => n.AlunoId == Bruno));
        }

        [Fact]
        public async Task Matricular_Duplicado_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            await service.RealizarMatriculaAsync(Carla, JavaBackEnd);
            var resultado = await service.RealizarMatriculaAsync(Carla, JavaBackEnd);

            Assert.False(resultado.Sucesso);
            Assert.Equal("O aluno ja esta matriculado neste curso.", resultado.Mensagem);
            Assert.Equal(1, await context.Matriculas.CountAsync(m => m.AlunoId == Carla));
            Assert.Equal(19, (await context.Cursos.FindAsync(JavaBackEnd))!.Vagas);
        }

        [Fact]
        public async Task Matricular_JaNaFila_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            await service.RealizarMatriculaAsync(Bruno, GestaoDeProjetos);
            var resultado = await service.RealizarMatriculaAsync(Bruno, GestaoDeProjetos);

            Assert.False(resultado.Sucesso);
            Assert.Equal("O aluno ja esta na lista de espera deste curso.", resultado.Mensagem);
            Assert.Equal(1, await context.ListasEspera.CountAsync());
        }

        [Fact]
        public async Task Cancelar_PromovePrimeiroDaFila()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            await service.RealizarMatriculaAsync(Diego, GestaoDeProjetos);
            var resultado = await service.CancelarMatriculaAsync(1);

            Assert.True(resultado.Sucesso);
            Assert.Equal("Matricula cancelada. O aluno Diego Rocha da lista de espera foi matriculado.", resultado.Mensagem);
            Assert.Equal("Cancelado", (await context.Matriculas.FindAsync(1))!.Situacao);
            var matriculaDiego = await context.Matriculas.SingleAsync(m => m.AlunoId == Diego && m.CursoId == GestaoDeProjetos);
            Assert.Equal("Cursando", matriculaDiego.Situacao);
            Assert.Empty(await context.ListasEspera.ToListAsync());
            Assert.Equal(0, (await context.Cursos.FindAsync(GestaoDeProjetos))!.Vagas);
        }

        [Fact]
        public async Task Cancelar_RenumeraFila()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            await service.RealizarMatriculaAsync(Bruno, GestaoDeProjetos);
            await service.RealizarMatriculaAsync(Diego, GestaoDeProjetos);
            await service.CancelarMatriculaAsync(1);

            Assert.True(await context.Matriculas.AnyAsync(m => m.AlunoId == Bruno && m.CursoId == GestaoDeProjetos && m.Situacao == "Cursando"));
            var fila = await context.ListasEspera.ToListAsync();
            Assert.Single(fila);
            Assert.Equal(Diego, fila[0].AlunoId);
            Assert.Equal(1, fila[0].Posicao);
        }

        [Fact]
        public async Task Cancelar_CriaNotificacaoParaAlunoPromovido()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            await service.RealizarMatriculaAsync(Bruno, GestaoDeProjetos);
            await service.CancelarMatriculaAsync(1);

            Assert.True(await context.Notificacoes.AnyAsync(n => n.AlunoId == Bruno && n.Mensagem.Contains("Abriu uma vaga no curso Gestao de Projetos")));
            Assert.True(await context.Notificacoes.AnyAsync(n => n.AlunoId == Ana));
        }

        [Fact]
        public async Task ConfirmarPagamento_GravaValorDoCurso()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);

            var resultado = await service.ConfirmarPagamentoAsync(id);

            Assert.True(resultado.Sucesso);
            var matricula = await context.Matriculas.FindAsync(id);
            Assert.Equal("PAGO", matricula!.StatusPagamento);
            Assert.Equal(250.00, matricula.ValorPago);
        }

        [Fact]
        public async Task ConfirmarPagamento_DuasVezes_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);

            await service.ConfirmarPagamentoAsync(id);
            var resultado = await service.ConfirmarPagamentoAsync(id);

            Assert.False(resultado.Sucesso);
            Assert.Equal("Pagamento ja confirmado.", resultado.Mensagem);
        }

        [Fact]
        public async Task Certificado_SemPagamento_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);
            await service.ConcluirMatriculaAsync(id);

            var resultado = await service.EmitirCertificadoAsync(id);

            Assert.False(resultado.Sucesso);
            Assert.Equal("O certificado so pode ser emitido para curso concluido e pago.", resultado.Mensagem);
            Assert.Empty(await context.Certificados.ToListAsync());
        }

        [Fact]
        public async Task Certificado_ConcluidoEPago_GeraCodigo()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);
            await service.ConfirmarPagamentoAsync(id);
            await service.ConcluirMatriculaAsync(id);

            var resultado = await service.EmitirCertificadoAsync(id);

            Assert.True(resultado.Sucesso);
            var certificado = await context.Certificados.SingleAsync();
            Assert.StartsWith("CERT-SABER-" + id + "-", certificado.CodigoAutenticacao);
            Assert.Contains(certificado.CodigoAutenticacao, resultado.Mensagem);
        }

        [Fact]
        public async Task Certificado_EmitirDuasVezes_NaoDuplica()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);
            await service.ConfirmarPagamentoAsync(id);
            await service.ConcluirMatriculaAsync(id);

            await service.EmitirCertificadoAsync(id);
            var resultado = await service.EmitirCertificadoAsync(id);

            Assert.True(resultado.Sucesso);
            var certificado = await context.Certificados.SingleAsync();
            Assert.Contains(certificado.CodigoAutenticacao, resultado.Mensagem);
        }

        [Fact]
        public async Task Avaliar_CursoConcluido_AtualizaNotaMedia()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int idCarla = await MatricularAsync(context, service, Carla, JavaBackEnd);
            int idBruno = await MatricularAsync(context, service, Bruno, JavaBackEnd);
            await service.ConcluirMatriculaAsync(idCarla);
            await service.ConcluirMatriculaAsync(idBruno);

            var resultado = await service.AvaliarCursoAsync(idCarla, 5, "Otimo");
            await service.AvaliarCursoAsync(idBruno, 4, null);

            Assert.True(resultado.Sucesso);
            Assert.Equal(4.5, (await context.Cursos.FindAsync(JavaBackEnd))!.NotaMedia);
        }

        [Fact]
        public async Task Avaliar_NotaInvalida_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);
            await service.ConcluirMatriculaAsync(id);

            var resultado = await service.AvaliarCursoAsync(id, 6, null);

            Assert.False(resultado.Sucesso);
            Assert.Equal("A nota deve ser de 1 a 5.", resultado.Mensagem);
            Assert.Empty(await context.Avaliacoes.ToListAsync());
        }

        [Fact]
        public async Task Avaliar_DuasVezes_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);
            await service.ConcluirMatriculaAsync(id);

            await service.AvaliarCursoAsync(id, 5, null);
            var resultado = await service.AvaliarCursoAsync(id, 3, null);

            Assert.False(resultado.Sucesso);
            Assert.Equal("Este curso ja foi avaliado nesta matricula.", resultado.Mensagem);
            Assert.Equal(1, await context.Avaliacoes.CountAsync());
        }

        [Fact]
        public async Task ConfirmarPagamento_MatriculaCancelada_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int id = await MatricularAsync(context, service, Carla, JavaBackEnd);
            await service.CancelarMatriculaAsync(id);

            var resultado = await service.ConfirmarPagamentoAsync(id);

            Assert.False(resultado.Sucesso);
            Assert.Equal("Matricula cancelada nao pode ser paga.", resultado.Mensagem);
            var matricula = await context.Matriculas.FindAsync(id);
            Assert.Equal("PENDENTE", matricula!.StatusPagamento);
            Assert.Equal(0, matricula.ValorPago);
        }

        [Fact]
        public async Task Matricular_CursoLotado_RetornaFoiParaListaEspera()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            var lotado = await service.RealizarMatriculaAsync(Bruno, GestaoDeProjetos);
            var comVaga = await service.RealizarMatriculaAsync(Bruno, JavaBackEnd);

            Assert.True(lotado.Sucesso);
            Assert.True(lotado.FoiParaListaEspera);
            Assert.True(comVaga.Sucesso);
            Assert.False(comVaga.FoiParaListaEspera);
        }

        [Fact]
        public async Task ExcluirCurso_ComMatricula_RetornaErro()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            var resultado = await service.ExcluirCursoAsync(GestaoDeProjetos);

            Assert.False(resultado.Sucesso);
            Assert.Equal("Nao e possivel excluir um curso com matriculas.", resultado.Mensagem);
            Assert.NotNull(await context.Cursos.FindAsync(GestaoDeProjetos));
        }

        [Fact]
        public async Task ExcluirAluno_SemMatricula_Exclui()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);

            var resultado = await service.ExcluirAlunoAsync(Diego);

            Assert.True(resultado.Sucesso);
            Assert.False(await context.Alunos.AnyAsync(a => a.Id == Diego));
            Assert.Equal(3, await context.Alunos.CountAsync());
        }

        [Fact]
        public async Task Relatorio_ContaMatriculasPorSituacaoEValorRecebido()
        {
            using var context = CriarContexto();
            var service = new MatriculaService(context);
            int idBruno = await MatricularAsync(context, service, Bruno, JavaBackEnd);
            int idCarla = await MatricularAsync(context, service, Carla, JavaBackEnd);
            int idDiego = await MatricularAsync(context, service, Diego, JavaBackEnd);
            await service.ConfirmarPagamentoAsync(idBruno);
            await service.ConfirmarPagamentoAsync(idDiego);
            await service.ConcluirMatriculaAsync(idDiego);
            await service.CancelarMatriculaAsync(idCarla);
            await service.RealizarMatriculaAsync(Bruno, GestaoDeProjetos);

            var relatorio = await service.GerarRelatorioAsync();

            var java = relatorio.Single(r => r.Curso == "Java Back-End");
            Assert.Equal(1, java.Cursando);
            Assert.Equal(1, java.Concluidos);
            Assert.Equal(1, java.Cancelados);
            Assert.Equal(0, java.NaFila);
            Assert.Equal(500.00, java.ValorRecebido);

            var gestao = relatorio.Single(r => r.Curso == "Gestao de Projetos");
            Assert.Equal(1, gestao.Cursando);
            Assert.Equal(1, gestao.NaFila);
            Assert.Equal(0, gestao.ValorRecebido);
            Assert.Equal(3, relatorio.Count);
        }
    }
}
