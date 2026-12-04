using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Matriculas
{
    public class IndexModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public IndexModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public List<Matricula> Matriculas { get; set; } = new List<Matricula>();

        [BindProperty(SupportsGet = true)]
        public string? Busca { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CursoId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Situacao { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Pagina { get; set; } = 1;

        public int TamanhoPagina { get; } = 20;

        public int TotalMatriculas { get; set; }

        public int TotalPaginas { get; set; }

        public SelectList Cursos { get; set; } = null!;

        public async Task OnGetAsync()
        {
            var cursos = await _context.Cursos.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();
            Cursos = new SelectList(cursos, "Id", "Nome");

            IQueryable<Matricula> consulta = _context.Matriculas.AsNoTracking()
                .Include(m => m.Aluno)
                .Include(m => m.Curso);

            if (!string.IsNullOrWhiteSpace(Busca))
            {
                string termo = "%" + Busca.Trim() + "%";
                consulta = consulta.Where(m => m.Aluno != null &&
                    (EF.Functions.Like(m.Aluno.Nome, termo) || EF.Functions.Like(m.Aluno.Email, termo)));
            }
            if (CursoId.HasValue)
            {
                consulta = consulta.Where(m => m.CursoId == CursoId.Value);
            }
            if (!string.IsNullOrWhiteSpace(Situacao))
            {
                consulta = consulta.Where(m => m.Situacao == Situacao);
            }

            TotalMatriculas = await consulta.CountAsync();
            TotalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalMatriculas / TamanhoPagina));
            Pagina = Math.Clamp(Pagina, 1, TotalPaginas);
            Matriculas = await consulta
                .OrderByDescending(m => m.DataInicio)
                .ThenByDescending(m => m.Id)
                .Skip((Pagina - 1) * TamanhoPagina)
                .Take(TamanhoPagina)
                .ToListAsync();
        }
    }
}
