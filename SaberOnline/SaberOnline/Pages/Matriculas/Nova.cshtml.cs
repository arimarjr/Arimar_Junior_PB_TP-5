using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Services;

namespace SaberOnline.Pages.Matriculas
{
    public class NovaModel : PageModel
    {
        private readonly SaberOnlineContext _context;
        private readonly MatriculaService _service;

        public NovaModel(SaberOnlineContext context, MatriculaService service)
        {
            _context = context;
            _service = service;
        }

        [BindProperty]
        public int AlunoId { get; set; }

        [BindProperty]
        public int CursoId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Busca { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? AlunoSelecionadoId { get; set; }

        public SelectList Alunos { get; set; } = null!;

        public SelectList Cursos { get; set; } = null!;

        public int TotalEncontrado { get; set; }

        public async Task OnGetAsync()
        {
            await CarregarListasAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var resultado = await _service.RealizarMatriculaAsync(AlunoId, CursoId);

            if (!resultado.Sucesso)
            {
                TempData["Erro"] = resultado.Mensagem;
                await CarregarListasAsync();
                return Page();
            }

            TempData["Mensagem"] = resultado.Mensagem;

            if (resultado.FoiParaListaEspera)
            {
                return Redirect("/ListaEspera");
            }

            return RedirectToPage("Index");
        }

        private async Task CarregarListasAsync()
        {
            var culturaBr = new CultureInfo("pt-BR");

            var alunos = _context.Alunos.AsNoTracking();
            int? alunoId = AlunoId > 0 ? AlunoId : AlunoSelecionadoId;
            if (alunoId.HasValue)
            {
                alunos = alunos.Where(a => a.Id == alunoId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(Busca) && Busca.Trim().Length >= 2)
            {
                string termo = "%" + Busca.Trim() + "%";
                alunos = alunos.Where(a => EF.Functions.Like(a.Nome, termo) || EF.Functions.Like(a.Email, termo));
            }
            else
            {
                alunos = alunos.Where(a => false);
            }

            var itensAluno = await alunos.OrderBy(a => a.Nome).ThenBy(a => a.Id)
                .Take(20)
                .Select(a => new { a.Id, Texto = a.Nome + " (" + a.Email + ")" })
                .ToListAsync();
            TotalEncontrado = itensAluno.Count;
            Alunos = new SelectList(itensAluno, "Id", "Texto", alunoId);

            var cursos = await _context.Cursos.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();
            var itensCurso = cursos.Select(c => new
            {
                c.Id,
                Texto = c.Nome + " - " + c.Preco.ToString("C", culturaBr) + " - " + (c.Vagas > 0 ? c.Vagas + " vagas" : "lotado")
            }).ToList();
            Cursos = new SelectList(itensCurso, "Id", "Texto");
        }
    }
}
