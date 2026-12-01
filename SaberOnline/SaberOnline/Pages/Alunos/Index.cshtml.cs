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

        public async Task OnGetAsync()
        {
            Alunos = await _context.Alunos
                .Include(a => a.Matriculas)
                .OrderBy(a => a.Nome)
                .ToListAsync();
        }
    }
}
