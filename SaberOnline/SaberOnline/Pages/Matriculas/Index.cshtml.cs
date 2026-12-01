using Microsoft.AspNetCore.Mvc.RazorPages;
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

        public async Task OnGetAsync()
        {
            Matriculas = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .OrderByDescending(m => m.DataInicio)
                .ThenByDescending(m => m.Id)
                .ToListAsync();
        }
    }
}
