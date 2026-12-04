using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Alunos
{
    public class IndexModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public IndexModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public List<Aluno> Alunos { get; set; } = new List<Aluno>();

        [BindProperty(SupportsGet = true)]
        public string? Busca { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Pagina { get; set; } = 1;

        public int TamanhoPagina { get; } = 20;

        public int TotalAlunos { get; set; }

        public int TotalPaginas { get; set; }

        public Dictionary<int, int> QuantidadeMatriculas { get; set; } = new Dictionary<int, int>();

        public async Task OnGetAsync()
        {
            var consulta = _context.Alunos.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(Busca))
            {
                string termo = "%" + Busca.Trim() + "%";
                consulta = consulta.Where(a => EF.Functions.Like(a.Nome, termo) || EF.Functions.Like(a.Email, termo));
            }

            TotalAlunos = await consulta.CountAsync();
            TotalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalAlunos / TamanhoPagina));
            Pagina = Math.Clamp(Pagina, 1, TotalPaginas);
            Alunos = await consulta
                .OrderBy(a => a.Nome)
                .ThenBy(a => a.Id)
                .Skip((Pagina - 1) * TamanhoPagina)
                .Take(TamanhoPagina)
                .ToListAsync();

            var ids = Alunos.Select(a => a.Id).ToList();
            QuantidadeMatriculas = await _context.Matriculas.AsNoTracking()
                .Where(m => ids.Contains(m.AlunoId))
                .GroupBy(m => m.AlunoId)
                .Select(g => new { AlunoId = g.Key, Quantidade = g.Count() })
                .ToDictionaryAsync(x => x.AlunoId, x => x.Quantidade);
        }
    }
}
