using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Services
{
    public class MatriculaService
    {
        private readonly SaberOnlineContext _context;

        public MatriculaService(SaberOnlineContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacao> RealizarMatriculaAsync(int alunoId, int cursoId)
        {
            var aluno = await _context.Alunos.FindAsync(alunoId);
            var curso = await _context.Cursos.FindAsync(cursoId);

            if (aluno == null || curso == null)
            {
                return ResultadoOperacao.Erro("Aluno ou curso nao encontrado.");
            }

            bool jaMatriculado = await _context.Matriculas
                .AnyAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId && m.Situacao == "Cursando");

            if (jaMatriculado)
            {
                return ResultadoOperacao.Erro("O aluno ja esta matriculado neste curso.");
            }

            if (curso.TemVagaDisponivel())
            {
                CriarMatricula(alunoId, cursoId);
                curso.DecrementarVaga();
                CriarNotificacao(alunoId, "Matricula confirmada no curso " + curso.Nome + ".");
                await _context.SaveChangesAsync();
                return ResultadoOperacao.Ok("Matricula realizada com sucesso.");
            }

            bool jaNaFila = await _context.ListasEspera
                .AnyAsync(l => l.AlunoId == alunoId && l.CursoId == cursoId);

            if (jaNaFila)
            {
                return ResultadoOperacao.Erro("O aluno ja esta na lista de espera deste curso.");
            }

            int posicao = await _context.ListasEspera.CountAsync(l => l.CursoId == cursoId) + 1;

            var item = new ListaEspera
            {
                AlunoId = alunoId,
                CursoId = cursoId,
                DataSolicitacao = DateTime.Now,
                Posicao = posicao
            };
            _context.ListasEspera.Add(item);
            CriarNotificacao(alunoId, "Voce entrou na lista de espera do curso " + curso.Nome + " na posicao " + posicao + ".");
            await _context.SaveChangesAsync();

            var resultadoFila = ResultadoOperacao.Ok("Curso lotado. Aluno incluido na lista de espera na posicao " + posicao + ".");
            resultadoFila.FoiParaListaEspera = true;
            return resultadoFila;
        }

        public async Task<ResultadoOperacao> ConfirmarPagamentoAsync(int matriculaId)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == matriculaId);

            if (matricula == null || matricula.Curso == null)
            {
                return ResultadoOperacao.Erro("Matricula nao encontrada.");
            }

            if (matricula.Situacao == "Cancelado")
            {
                return ResultadoOperacao.Erro("Matricula cancelada nao pode ser paga.");
            }

            if (matricula.StatusPagamento != "PENDENTE")
            {
                return ResultadoOperacao.Erro("Pagamento ja confirmado.");
            }

            matricula.ConfirmarPagamento(matricula.Curso.Preco);
            CriarNotificacao(matricula.AlunoId, "Pagamento confirmado no curso " + matricula.Curso.Nome + ".");
            await _context.SaveChangesAsync();

            return ResultadoOperacao.Ok("Pagamento confirmado.");
        }

        public async Task<ResultadoOperacao> ConcluirMatriculaAsync(int matriculaId)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == matriculaId);

            if (matricula == null || matricula.Curso == null)
            {
                return ResultadoOperacao.Erro("Matricula nao encontrada.");
            }

            if (matricula.Situacao != "Cursando")
            {
                return ResultadoOperacao.Erro("So e possivel concluir matricula com situacao Cursando.");
            }

            matricula.ConcluirMatricula();
            CriarNotificacao(matricula.AlunoId, "Parabens, voce concluiu o curso " + matricula.Curso.Nome + ".");
            await _context.SaveChangesAsync();

            return ResultadoOperacao.Ok("Matricula concluida.");
        }

        public async Task<ResultadoOperacao> CancelarMatriculaAsync(int matriculaId)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == matriculaId);

            if (matricula == null || matricula.Curso == null)
            {
                return ResultadoOperacao.Erro("Matricula nao encontrada.");
            }

            if (matricula.Situacao != "Cursando")
            {
                return ResultadoOperacao.Erro("So e possivel cancelar matricula com situacao Cursando.");
            }

            matricula.CancelarMatricula();
            matricula.Curso.IncrementarVaga();
            CriarNotificacao(matricula.AlunoId, "Sua matricula no curso " + matricula.Curso.Nome + " foi cancelada.");
            await _context.SaveChangesAsync();

            string? promovido = await PromoverListaEsperaAsync(matricula.CursoId);

            if (promovido != null)
            {
                return ResultadoOperacao.Ok("Matricula cancelada. O aluno " + promovido + " da lista de espera foi matriculado.");
            }

            return ResultadoOperacao.Ok("Matricula cancelada.");
        }

        public async Task<string?> PromoverListaEsperaAsync(int cursoId)
        {
            var curso = await _context.Cursos.FindAsync(cursoId);

            if (curso == null || !curso.TemVagaDisponivel())
            {
                return null;
            }

            var primeiro = await _context.ListasEspera
                .Include(l => l.Aluno)
                .Where(l => l.CursoId == cursoId)
                .OrderBy(l => l.Posicao)
                .FirstOrDefaultAsync();

            if (primeiro == null || primeiro.Aluno == null)
            {
                return null;
            }

            CriarMatricula(primeiro.AlunoId, cursoId);
            curso.DecrementarVaga();
            _context.ListasEspera.Remove(primeiro);
            CriarNotificacao(primeiro.AlunoId, "Abriu uma vaga no curso " + curso.Nome + " e sua matricula foi feita automaticamente.");
            await _context.SaveChangesAsync();

            await RenumerarFilaAsync(cursoId);

            return primeiro.Aluno.Nome;
        }

        public async Task<ResultadoOperacao> SairDaListaEsperaAsync(int listaEsperaId)
        {
            var item = await _context.ListasEspera
                .Include(l => l.Curso)
                .FirstOrDefaultAsync(l => l.Id == listaEsperaId);

            if (item == null)
            {
                return ResultadoOperacao.Erro("Item da lista de espera nao encontrado.");
            }

            int cursoId = item.CursoId;
            string nomeCurso = item.Curso != null ? item.Curso.Nome : string.Empty;

            _context.ListasEspera.Remove(item);
            CriarNotificacao(item.AlunoId, "Voce saiu da lista de espera do curso " + nomeCurso + ".");
            await _context.SaveChangesAsync();

            await RenumerarFilaAsync(cursoId);

            return ResultadoOperacao.Ok("Aluno removido da lista de espera.");
        }

        public async Task<ResultadoOperacao> EmitirCertificadoAsync(int matriculaId)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Curso)
                .Include(m => m.Certificado)
                .FirstOrDefaultAsync(m => m.Id == matriculaId);

            if (matricula == null)
            {
                return ResultadoOperacao.Erro("Matricula nao encontrada.");
            }

            if (matricula.Situacao != "Concluido" || matricula.StatusPagamento != "PAGO")
            {
                return ResultadoOperacao.Erro("O certificado so pode ser emitido para curso concluido e pago.");
            }

            if (matricula.Certificado != null)
            {
                return ResultadoOperacao.Ok("Certificado ja emitido. Codigo: " + matricula.Certificado.CodigoAutenticacao);
            }

            var certificado = new Certificado
            {
                MatriculaId = matricula.Id,
                CodigoAutenticacao = Certificado.GerarCodigoAutenticacao(matricula.Id),
                DataEmissao = DateTime.Now
            };
            _context.Certificados.Add(certificado);

            string nomeCurso = matricula.Curso != null ? matricula.Curso.Nome : string.Empty;
            CriarNotificacao(matricula.AlunoId, "Seu certificado do curso " + nomeCurso + " foi emitido. Codigo: " + certificado.CodigoAutenticacao + ".");
            await _context.SaveChangesAsync();

            return ResultadoOperacao.Ok("Certificado emitido. Codigo: " + certificado.CodigoAutenticacao);
        }

        public async Task<ResultadoOperacao> AvaliarCursoAsync(int matriculaId, int nota, string? comentario)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Curso)
                .Include(m => m.Avaliacao)
                .FirstOrDefaultAsync(m => m.Id == matriculaId);

            if (matricula == null || matricula.Curso == null)
            {
                return ResultadoOperacao.Erro("Matricula nao encontrada.");
            }

            if (matricula.Situacao != "Concluido")
            {
                return ResultadoOperacao.Erro("So e possivel avaliar curso concluido.");
            }

            if (!Avaliacao.ValidarNota(nota))
            {
                return ResultadoOperacao.Erro("A nota deve ser de 1 a 5.");
            }

            if (matricula.Avaliacao != null)
            {
                return ResultadoOperacao.Erro("Este curso ja foi avaliado nesta matricula.");
            }

            var avaliacao = new Avaliacao
            {
                MatriculaId = matricula.Id,
                Nota = nota,
                Comentario = comentario,
                DataAvaliacao = DateTime.Now
            };
            _context.Avaliacoes.Add(avaliacao);
            CriarNotificacao(matricula.AlunoId, "Obrigado por avaliar o curso " + matricula.Curso.Nome + ".");
            await _context.SaveChangesAsync();

            var notas = await _context.Avaliacoes
                .Where(a => a.Matricula != null && a.Matricula.CursoId == matricula.CursoId)
                .Select(a => a.Nota)
                .ToListAsync();

            matricula.Curso.RecalcularNotaMedia(notas);
            await _context.SaveChangesAsync();

            return ResultadoOperacao.Ok("Avaliacao registrada.");
        }

        public async Task<List<ItemRelatorio>> GerarRelatorioAsync()
        {
            var cursos = await _context.Cursos
                .Include(c => c.Matriculas)
                .Include(c => c.ListaEspera)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            var relatorio = new List<ItemRelatorio>();

            foreach (var curso in cursos)
            {
                relatorio.Add(new ItemRelatorio
                {
                    Curso = curso.Nome,
                    Cursando = curso.Matriculas.Count(m => m.Situacao == "Cursando"),
                    Concluidos = curso.Matriculas.Count(m => m.Situacao == "Concluido"),
                    Cancelados = curso.Matriculas.Count(m => m.Situacao == "Cancelado"),
                    NaFila = curso.ListaEspera.Count,
                    ValorRecebido = curso.Matriculas.Where(m => m.StatusPagamento == "PAGO").Sum(m => m.ValorPago),
                    NotaMedia = curso.NotaMedia
                });
            }

            return relatorio;
        }

        public async Task<ResultadoOperacao> ExcluirCursoAsync(int cursoId)
        {
            var curso = await _context.Cursos.FindAsync(cursoId);

            if (curso == null)
            {
                return ResultadoOperacao.Erro("Curso nao encontrado.");
            }

            bool temMatricula = await _context.Matriculas.AnyAsync(m => m.CursoId == cursoId);
            bool temFila = await _context.ListasEspera.AnyAsync(l => l.CursoId == cursoId);

            if (temMatricula || temFila)
            {
                return ResultadoOperacao.Erro("Nao e possivel excluir um curso com matriculas.");
            }

            _context.Cursos.Remove(curso);
            await _context.SaveChangesAsync();

            return ResultadoOperacao.Ok("Curso excluido com sucesso.");
        }

        public async Task<ResultadoOperacao> ExcluirAlunoAsync(int alunoId)
        {
            var aluno = await _context.Alunos.FindAsync(alunoId);

            if (aluno == null)
            {
                return ResultadoOperacao.Erro("Aluno nao encontrado.");
            }

            bool temMatricula = await _context.Matriculas.AnyAsync(m => m.AlunoId == alunoId);
            bool temFila = await _context.ListasEspera.AnyAsync(l => l.AlunoId == alunoId);

            if (temMatricula || temFila)
            {
                return ResultadoOperacao.Erro("Nao e possivel excluir um aluno com matriculas.");
            }

            var notificacoes = await _context.Notificacoes.Where(n => n.AlunoId == alunoId).ToListAsync();
            _context.Notificacoes.RemoveRange(notificacoes);
            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();

            return ResultadoOperacao.Ok("Aluno excluido com sucesso.");
        }

        private void CriarMatricula(int alunoId, int cursoId)
        {
            var matricula = new Matricula
            {
                AlunoId = alunoId,
                CursoId = cursoId,
                DataInicio = DateTime.Today,
                Situacao = "Cursando",
                StatusPagamento = "PENDENTE",
                ValorPago = 0,
                PercentualConclusao = 0
            };
            _context.Matriculas.Add(matricula);
        }

        private void CriarNotificacao(int alunoId, string mensagem)
        {
            var notificacao = new Notificacao
            {
                AlunoId = alunoId,
                Mensagem = mensagem,
                DataEnvio = DateTime.Now
            };
            _context.Notificacoes.Add(notificacao);
        }

        private async Task RenumerarFilaAsync(int cursoId)
        {
            var fila = await _context.ListasEspera
                .Where(l => l.CursoId == cursoId)
                .OrderBy(l => l.Posicao)
                .ToListAsync();

            for (int i = 0; i < fila.Count; i++)
            {
                fila[i].AtualizarPosicao(i + 1);
            }

            await _context.SaveChangesAsync();
        }
    }
}
